using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using static ITQLankaAPI.Models.PriceReq;

namespace ITQLankaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AirPriceController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AirPriceController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("air-price")]
        public async Task<IActionResult> AirPrice([FromBody] PriceReq request, [FromHeader(Name = "Authorization")] string authorizationHeader)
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

                var airrequest = new AirPrice.EnclosureClass
                {
                    OfferQueryBuildFromProducts = new AirPrice.OfferQueryBuildFromProducts
                    {
                    BuildFromProductsRequest = new AirPrice.BuildFromProductsRequestAir
                    {
                        PassengerCriteria = new List<AirPrice.PassengerCriteria>
                        {
                            new AirPrice.PassengerCriteria
                            {
                                Number = 1,
                                PassengerTypeCode = "ADT"
                            }
                        },
                        ProductCriteriaAir = new List<AirPrice.ProductCriteriaAir>
                        {
                            new AirPrice.ProductCriteriaAir
                            {
                                Sequence = 1,
                                SpecificFlightCriteria = new List<AirPrice.SpecificFlightCriteria>
                                {
                                    new AirPrice.SpecificFlightCriteria
                                    {
                                        FlightNumber = "225",
                                        Carrier = "UL",
                                        DepartureDate = "2025-01-04",
                                        DepartureTime = "18:40:00",
                                        ArrivalDate = "2025-01-04",
                                        ArrivalTime = "21:50:00",
                                        From = "CMB",
                                        To = "DXB",
                                        ClassOfService = "I",
                                        Cabin = "Business",
                                        SegmentSequence = 1,
                                        BrandTier = "",
                                        AvailabilitySourceCode = "S",
                                        ContentSource = "GDS"
                                    }
                                }
                            }
                        }
                        }
                    }
                };




                var requestContent = JsonConvert.SerializeObject(airrequest);
                //string json = JsonConvert.SerializeObject(request, Formatting.Indented);


                var client = _httpClientFactory.CreateClient();
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://api.pp.travelport.com/11/air/price/offers/buildfromproducts")
                {
                    Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                };
                httpRequestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authorizationHeader.Replace("Bearer ", ""));
                httpRequestMessage.Headers.Add("Accept", "application/json");
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                httpRequestMessage.Headers.Add("taxBreakDown", "true");

                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return Ok(responseBody);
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

    }
}
