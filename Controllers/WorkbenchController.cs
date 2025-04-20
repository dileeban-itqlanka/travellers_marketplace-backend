using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Any;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Text;

namespace ITQLankaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkbenchController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public WorkbenchController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("initialize")]
        public async Task<IActionResult> Workbench([FromHeader(Name = "Authorization")] string authorizationHeader, [FromBody] dynamic requestBody)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
            {
                return BadRequest("Invalid or missing Authorization header.");
            }

            var token = authorizationHeader.Replace("Bearer ", string.Empty);

            try
            {
                var initializeRequest = new Workbench
                {
                    ReservationID = new ReservationID()
                };

                var requestContent = JsonConvert.SerializeObject(initializeRequest);

                var client = _httpClientFactory.CreateClient();
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://api.pp.travelport.com/11/air/book/session/reservationworkbench")
                {
                    Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                };
                httpRequestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                httpRequestMessage.Headers.Add("Accept", "application/json");
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "E41F154B-04FC-46AD-9089-011C0C9C4089");
                httpRequestMessage.Headers.Add("taxBreakDown", "true");

                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var responseObject = JsonConvert.DeserializeObject<dynamic>(responseBody);
                    //string reservationId = responseObject?.ReservationResponse.Reservation.Identifier.value;
                    string reservationId = responseObject.ReservationResponse.Reservation.Identifier.value;

                    if (string.IsNullOrEmpty(reservationId))
                    {
                        return StatusCode(500, "Failed to retrieve Reservation ID from the Travelport API.");
                    }


                    //var response = await client.SendAsync(httpRequestMessage);
                    //var responseBody = await response.Content.ReadAsStringAsync();
                    // Call AddOffer after successful initialization
                    var addOfferResponse = await AddOfferInternal(token, reservationId, requestBody);


                    return Ok(new { initializeResponse = reservationId });

                }
                else
                {
                    Console.WriteLine("Raw Error Response: " + responseBody);
                    return StatusCode((int)response.StatusCode, $"Error from Travelport API: {responseBody}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        private async Task<string> AddOfferInternal(string token, string reservationId, dynamic requestBody)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<JObject>(requestBody.ToString());

                string identifier = requestData["identifier"]?.ToString();
                string offerId = requestData["offerId"]?.ToString();
                string productId = requestData["productId"]?.ToString();

                if (!string.IsNullOrEmpty(identifier) && identifier.EndsWith("_PC"))
                {
                    identifier = identifier.Substring(0, identifier.Length - 3); // Remove last 3 characters (_PC)
                }

                if (string.IsNullOrEmpty(identifier) || string.IsNullOrEmpty(offerId) || string.IsNullOrEmpty(productId))
                {
                    return "Error: Missing required fields in requestBody.";
                }

                var addOfferRequest = new
                {
                    OfferQueryBuildFromCatalogProductOfferings = new
                    {
                        BuildFromCatalogProductOfferingsRequest = new
                        {
                            @type = "BuildFromCatalogProductOfferingsRequestAir",
                            CatalogProductOfferingsIdentifier = new
                            {
                                Identifier = new { value = identifier }
                            },
                            CatalogProductOfferingSelection = new[]
                            {
                        new
                        {
                            CatalogProductOfferingIdentifier = new
                            {
                                Identifier = new { value = offerId }
                            },
                            ProductIdentifier = new[]
                            {
                                new { Identifier = new { value = productId } }
                            }
                        }
                    }
                        }
                    }
                };

                var requestContent = JsonConvert.SerializeObject(addOfferRequest);

                var client = _httpClientFactory.CreateClient();
                var url = $"https://api.pp.travelport.com/11/air/book/airoffer/reservationworkbench/{reservationId}/offers/buildfromcatalogproductofferings";

                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                };
                httpRequestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                httpRequestMessage.Headers.Add("Accept", "application/json");
                httpRequestMessage.Headers.Add("Content-Version", "11");
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "E41F154B-04FC-46AD-9089-011C0C9C4089");
                //httpRequestMessage.Headers.Add("taxBreakDown", "true");

                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                return responseBody;
            }
            catch (Exception ex)
            {
                return $"An error occurred in AddOffer: {ex.Message}";
            }
        }

        [HttpPost("fetch")]
        public async Task<IActionResult> GetReservation(
             [FromHeader(Name = "Authorization")] string authorizationHeader,
             [FromBody] ReservationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
            {
                return BadRequest("Invalid or missing Authorization header.");
            }

            var token = authorizationHeader.Replace("Bearer ", string.Empty);
            string baseURL = "https://your-external-api.com"; // Update with actual base URL
            string version = "v1"; // Update with actual API version

            string externalApiUrl = $"{baseURL}/{version}/air/book/reservation/reservations/{request.DevKitId}";

            try
            {
                var client = _httpClientFactory.CreateClient();
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, externalApiUrl);
                httpRequestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                httpRequestMessage.Headers.Add("Accept", "application/json");

                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var reservationResponse = JsonConvert.DeserializeObject<dynamic>(responseBody);
                    string reservationId = "496a40e6-e1a7-4bfc-9d9a-04d8e2690520"; // Replace with actual extraction logic

                    if (string.IsNullOrEmpty(reservationId))
                    {
                        return StatusCode(500, "Failed to retrieve Reservation ID from the external API.");
                    }

                    // Call ProcessReservationInternal after successful fetch
                    var processResponse = await ProcessReservationInternal(token, reservationId);

                    return Ok(new { reservationResponse, processResponse });
                }
                else
                {
                    return StatusCode((int)response.StatusCode, $"Error from external API: {responseBody}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        private async Task<string> ProcessReservationInternal(string token, string reservationId)
        {
            // Implement your logic for processing the reservation here
            await Task.Delay(500); // Simulating async work
            return $"Processed reservation with ID: {reservationId}";
        }
    }
}

public class ReservationRequest
{
    public string DevKitId { get; set; }
}