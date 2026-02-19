using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using static ITQLankaAPI.Models.AirPrice;
using static ITQLankaAPI.Models.PriceReq;
using System.Net.Http.Headers;
using Microsoft.Extensions.Caching.Distributed;

namespace ITQLankaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AirPriceController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IDistributedCache _distributedCache;

        public AirPriceController(IHttpClientFactory httpClientFactory, IDistributedCache distributedCache)
        {
            _httpClientFactory = httpClientFactory;
            _distributedCache = distributedCache;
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
                var catalogProductOfferingSelection = new List<AirPrice.CatalogProductOfferingSelection>
                {
                    new AirPrice.CatalogProductOfferingSelection
                    {
                        CatalogProductOfferingIdentifier = new AirPrice.CatalogProductOfferingIdentifier
                        {
                            Identifier = new AirPrice.Identifier
                            {
                                Value = request.DepartureId
                                       
                            }
                        },
                        ProductIdentifiers = new List<AirPrice.ProductIdentifier>
                        {
                            new AirPrice.ProductIdentifier
                            {
                                Identifier = new AirPrice.Identifier
                                {
                                    Value = request.DeparturePid
                                }
                            }
                        }
                    }
                };

                // Add return segment if return data is available
                if (!string.IsNullOrEmpty(request.ReturnId) && !string.IsNullOrEmpty(request.ReturnPid))
                {
                    catalogProductOfferingSelection.Add(new AirPrice.CatalogProductOfferingSelection
                    {
                        CatalogProductOfferingIdentifier = new AirPrice.CatalogProductOfferingIdentifier
                        {
                            Identifier = new AirPrice.Identifier
                            {
                                Value = request.ReturnId
                            }
                        },
                        ProductIdentifiers = new List<AirPrice.ProductIdentifier>
                        {
                            new AirPrice.ProductIdentifier
                            {
                                Identifier = new AirPrice.Identifier
                                {
                                    Value = request.ReturnPid
                                }
                            }
                        }
                    });
                }

                var airRequest = new AirPrice.EnclosureClass
                {
                    OfferQueryBuildFromCatalogProductOfferings = new AirPrice.OfferQueryBuildFromCatalogProductOfferings
                    {
                        BuildFromCatalogProductOfferingsRequest = new AirPrice.BuildFromCatalogProductOfferingsRequest
                        {
                            Type = "BuildFromCatalogProductOfferingsRequestAir",
                            ValidateInventoryInd = true,
                            CatalogProductOfferingsIdentifier = new AirPrice.CatalogProductOfferingsIdentifier
                            {
                                Identifier = new AirPrice.Identifier
                                {
                                    Value = request.Identifier
                                }
                            },
                            CatalogProductOfferingSelection = catalogProductOfferingSelection
                        }
                    }
                };



                var requestContent = JsonConvert.SerializeObject(airRequest);
                //string json = JsonConvert.SerializeObject(request, Formatting.Indented);


                var client = _httpClientFactory.CreateClient();
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://api.pp.travelport.net/11/air/price/offers/buildfromcatalogproductofferings")
                {
                    Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                };

                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                httpRequestMessage.Headers.Add("Accept", "application/json");
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                httpRequestMessage.Headers.Add("taxBreakDown", "true");
                httpRequestMessage.Headers.Add("Content-Version", "11");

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
