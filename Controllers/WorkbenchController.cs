using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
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
        public async Task<IActionResult> Workbench([FromHeader(Name = "Authorization")] string authorizationHeader)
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
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                httpRequestMessage.Headers.Add("taxBreakDown", "true");

                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var responseObject = JsonConvert.DeserializeObject<dynamic>(responseBody);
                    //string reservationId = responseObject?.ReservationResponse.Reservation.Identifier.value;
                    string reservationId = "496a40e6-e1a7-4bfc-9d9a-04d8e2690520";

                    if (string.IsNullOrEmpty(reservationId))
                    {
                        return StatusCode(500, "Failed to retrieve Reservation ID from the Travelport API.");
                    }


                    //var response = await client.SendAsync(httpRequestMessage);
                    //var responseBody = await response.Content.ReadAsStringAsync();
                    // Call AddOffer after successful initialization
                    var addOfferResponse = await AddOfferInternal(token, reservationId);


                    return Ok(new { initializeResponse = responseBody, addOfferResponse });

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

        private async Task<string> AddOfferInternal(string token, string reservationId)
        {
            try
            {
                var addOfferRequest = new Workbench
                {
                    ReservationID = new ReservationID()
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
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                httpRequestMessage.Headers.Add("taxBreakDown", "true");

                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                return responseBody;
            }
            catch (Exception ex)
            {
                return $"An error occurred in AddOffer: {ex.Message}";
            }
        }
    }
}
