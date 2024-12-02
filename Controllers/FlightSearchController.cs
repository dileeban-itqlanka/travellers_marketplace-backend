using ITQLankaAPI.Models;
using ITQLankaAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Globalization;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json.Linq;


namespace ITQLankaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlightSearchController : Controller
    {

        private readonly CatalogService _catalogService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IDistributedCache _distributedCache;


        public FlightSearchController(CatalogService catalogService, IHttpClientFactory httpClientFactory, IDistributedCache distributedCache)
        {
            _catalogService = catalogService;
            _httpClientFactory = httpClientFactory;
            _distributedCache = distributedCache;
        }

        [HttpPost("one-way")]
        public async Task<IActionResult> BookOneWayFlight([FromBody] FlightRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Generate a unique cache key based on the request
            //var cacheKey = GenerateCacheKey(request);

            try
            {
                // Check if the response is already in the cache
                //var cachedResponse = await _distributedCache.GetStringAsync(cacheKey);
                //if (cachedResponse != null)
                //{
                //    // Deserialize the cached response and return it
                //    var cachedResult = JsonConvert.DeserializeObject<SimplifiedResponse>(cachedResponse);
                //    return Ok(cachedResult);
                //}

                // Prepare the Travelport API request
                var travelportRequest = new CatalogProduct
                {
                    CatalogProductOfferingsQueryRequest = new CatalogProductOfferingsQueryRequest
                    {
                        CatalogProductOfferingsRequest = new CatalogProductOfferingsRequest
                        {
                            Type = "CatalogProductOfferingsRequestAir",
                            MaxNumberOfUpsellsToReturn = 4,
                            ContentSourceList = new List<string> { "GDS" },
                            PassengerCriteria = new List<PassengerCriteria>
                    {
                        new PassengerCriteria { Type = "PassengerCriteria", Number = request.Passengers.Adult, PassengerTypeCode = "ADT" },
                        new PassengerCriteria { Type = "PassengerCriteria", Number = request.Passengers.Child, PassengerTypeCode = "CHD" },
                        new PassengerCriteria { Type = "PassengerCriteria", Number = request.Passengers.Infant, PassengerTypeCode = "INF" }
                    },
                            SearchCriteriaFlight = new List<SearchCriteriaFlight>
                    {
                        new SearchCriteriaFlight
                        {
                            Type = "SearchCriteriaFlight",
                            DepartureDate = request.DepartureDate,
                            From = new Location { Value = request.OnewayDeparture },
                            To = new Location { Value = request.OnewayDestination }
                        }
                    },
                            SearchModifiersAir = new SearchModifiersAir
                            {
                                Type = "SearchModifiersAir",
                                cabinPreferences = new List<CabinPreference>
                        {
                            new CabinPreference
                            {
                                Type = "CabinPreference",
                                PreferenceType = "Permitted",
                                Cabins = new List<string> { request.SelectedClass }
                            }
                        }
                            }
                        }
                    }
                };

                var requestContent = JsonConvert.SerializeObject(travelportRequest);

                // Make the API call
                var client = _httpClientFactory.CreateClient();
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://api.pp.travelport.com/11/air/catalog/search/catalogproductofferings")
                {
                    Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                };

                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJkaXIiLCJlbmMiOiJBMTI4Q0JDLUhTMjU2IiwianRpIjoibGsycWgxaDBwMWk1In0..q34b_MWFzaTVosegQsUx2Q.PqbPWV6q2rPfrZ1u6xJljl2VYNB7ky8KOQDCP6Htfx_fJu2nu6xB0oPvHmyFlIZdlY9p5eWOJ0uxEMQHy-lT3oRMM5aaRvZ1fS_2s-6h7Vi2Xr3gsOiwKyEGv0HjejcKqOdayMoVIER2xRUt5OArUrhzHZsn7RDo6L86a5hUv2FAmRqsoYNX9AW8amH2QoGxCJXdEyu4CaVhyaPcgmWyMdlJN1-3upostfwVPVBkTwhSioCjV0ahLEDjkYN5OA64kfRwN2S8SqtRZZSLPqifcDl43E8p0z79PLN8DKzS_hzjhG5ccMseowqKuzfOzqINGW_6lGi_ji535GPTamGIqD1DwbPRv3H9p2bzq1jyghdqqk_g9tO1b5WMcTzGeTpQnmUgeypJp7sWuPpLg7oKuSIeqNfNn9dXayjfIQEWj9tpsMrhExghEMglDLw72VF90PBq2Cs6UXSUo2_1HOIlxF8aY9eIcrzOxiQp4H17cvGiG5ftUtiC8ZfprLJIsrJ1Pfd9GGEW6zl0_b9UhAh7m_I64CT6Bg-X0l_NnQa0m6YOwx2brYHkyGW5e3F6J3H5kD6FHkb2say0UEuxxZuBpNbFrogMsxkfwhEZd0nUYk7RCR0s8tpBpKPpVWD1-4i-UuESdAoZZwk2pQI1ppHg9Sa6yCFlJcAYERKOyTr-5XmxIgsTwO0m9g25XghqNUx0R983MtLch8SdHI12F7yW24Eq-qBudIpSdG_aYgfwhZSihDywzVNuPkdmtlm8BVSELKLWjH6pTDq6VEIfastyztLBjd5aJKcnEbVFfmz7uBzt3kClDe5XagPS3afuGSAFyUmML4YqGrJRv8slJAqO948yIkZiqWiJL7pRowpbTeyzQo-OOVV4wXMn1thu7o0phB-5JfKKWZ3QkAr08mIi3WEdvoOng6fdN-Xii9rd12fwRn4a90pwLKTZCVZGUGhR4CnbHIfHRxFjTO1QUJzuKX_LkA2dKjO6jp-t187tg9grO3BA4yAqlrWVUtd3COedXe7vqeyxPzohF_EyMGk424m1pKO1sAabsU4L0aGdAt0wOywj70_Gw7TftXe32HMJvmD_gEnlo4NauAnbZqS1OpRsfJw6a7okMkpLjGBnpGzaKClk4sbi3u9cRv32mDYS5au_QjRIVslRvaYc-AIMFN8ViKtFbtD9GjJ9IZXTJGMy2NDOFfk0SGkChtREZ1oLc7f5r6uazcPS2GgULvmTk_4_0diuGg0PYzCK8iHn7a-m-9it_revM4zTJanMjAE4ZoQo3iRKy05VopsZ-EO5u1peDE7RkZW687xgB2WFqT4bEoTp-SFKVeFPPp4ocN0ziIFXUUJhO4OFmJTN_0fC-oI-ZsWWe7kcyeC7Q7gaCeeXnUQ1nxzP62wjP199xduZVq0MRA8NVn3p7-TOhiRrQ2suYbVGymIJdbxR1nOde25VaR9VB3L6-yw-8wfDP1pWIwjA9sp3TMKbiZx-8elKRhL5FgVy86n3uP06oxaDSifuGqyp_IYfybym4enpeRWreW4_DfpEe8YbOtuVPeCovbtLqsumhiYKVVO-fEdsCDrzy7il3abMIUyy0Pa-nY7x174TpeMTIqVoSiO3uhUSSOPo-EhqV1Uho28ptH0VsheNszRz6q8jcVIbKkjkjPV0fKVPGRjZFDhBQLdn2s4dafGDfhAEivma8OUOCQZAshn1pXvJ5kZAQjJ2R5qG0yiMFERv5KKa_5TkpPUEsFbcwgjbek4bS7UUu1-VLMBjXiBPHdheON18sOZKHwP_C-3j-6sk-s4U9anM7uWPy9ri5mO-ZL0_qiUH8oNUDjaIyujbsJlY8hk-BWS3qznGu7j868_oBcNf-RyGZY-HD45DdihSewmvL3wHeqw0EgtRMELru4W4Af2dSHNXFTNA63vZA0a1aZsf-SHrwW9NMMhR-Ad04jxv1yYnc1nK2idayOb48w92MYx0KHQ6nVBmJTOz2_jpdeaNqk_Q9RWyZCTqt6fpffvxyTHv2tNhZTvMfIt1Kl3AUN25KOTMK5r0_fl9Xy3n7A4_DyR8rbIq-Ue9hguueeVfgFpmB_PDBzlkjGbbAnb7S_Dw0WE-5CuxSqyUH0cdgVhDE33S6PW5eBgCjpeao7KHggghABZ9O0dM45DGoOmY2ZhhE-DVTP_94dtyIXA3IC0aeccoz-Ak604-vRAYQCwpp08NFwA2K6UDycJebYuoZx-rPHfaf3GUdBQwx6IZja_gBjnBI6fCBkEf1emQVwFZA5J9ZH7BrIpkrnnp5Y6m5zBUC40IaA6gcOGayR87386-2UbXkqVsxaJqBv6ZkB1gpcrbbqwWvESyJdeEa6O0J5Y-RI57ki62waYwYsuV9Y15K3GPD7wkeSIZpdNi8BORZfpzX-G5Y4B0kNd0cS-AhQ6jVfFVoZR6RhQ8xXnUku3tXJeROhT6YAJOiyITXikikuISylMsR_JpI1YO-OtOhMugSD7FTTsRpWP0rMqj4hO7bLKk5fkT6PdFYlbhfD9oxchfuvFdUTsIUi3GUpKT1CkSnr3_g6y0WiLDJhRQFbYiLDG5dLguRqmQc8DK9__URACDeiveswdTSZGUy1lj8YCWGlMgn09FaUwFzRKnpCenHuaaFKXxodX9WtRFck3jbfX6TVKC8bEC8_o.ytRwgbsyhIdsy6XY4DMMWA");
                httpRequestMessage.Headers.Add("Accept", "application/json");
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                httpRequestMessage.Headers.Add("taxBreakDown", "true");

                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    // Cache the API response
                    // Cache the API response
                    //await _distributedCache.SetStringAsync(cacheKey, responseBody, new DistributedCacheEntryOptions
                    //{
                    //    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) // Set cache duration
                    //});
                    var apiResponse = JObject.Parse(responseBody); // Parse raw JSON
                    var simplifiedResponse = MapToCatalogProductOfferingsResponse(apiResponse); // Call your mapping function

                    // Optionally cache the response
                    // await _distributedCache.SetStringAsync(cacheKey, responseBody, new DistributedCacheEntryOptions
                    // {
                    //     AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
                    // });

                    // Deserialize the response and return it
                    //var simplifiedResponse = JsonConvert.DeserializeObject<SimplifiedResponse>(responseBody);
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

        private string GenerateCacheKey(FlightRequest request)
        {
            return $"{request.OnewayDeparture}-{request.OnewayDestination}-{request.DepartureDate:yyyy-MM-dd}-{request.SelectedClass}-{request.Passengers.Adult}-{request.Passengers.Child}-{request.Passengers.Infant}";
        }

        public static CatalogProductOfferingsResponse MapToCatalogProductOfferingsResponse(JObject apiResponse)
        {
            // Extract the Terms and Conditions as a dictionary for quick lookup
            var termsAndConditionsMap = apiResponse["CatalogProductOfferingsResponse"]?["TermsAndConditions"]
                ?.ToDictionary(t => t["id"]?.ToString(), t => t["text"]?.ToString());

            var response = new CatalogProductOfferingsResponse
            {
                TransactionId = apiResponse["CatalogProductOfferingsResponse"]?["transactionId"]?.ToString(),
                FlightOffers = apiResponse["CatalogProductOfferingsResponse"]?["CatalogProductOfferings"]?["CatalogProductOffering"]
                    ?.Select(offer => new FlightOffer
                    {
                        Sequence = Convert.ToInt32(offer["sequence"]),
                        Departure = offer["Departure"]?.ToString(),
                        Arrival = offer["Arrival"]?.ToString(),
                        BrandReferences = offer["Brand"]?.Select(b => b["BrandRef"]?.ToString()).ToList(),
                        ProductBrandOptions = offer["ProductBrandOptions"]
                            ?.Select(option => new ProductBrandOption
                            {
                                FlightRefs = option["flightRefs"]?.Select(f => f?.ToString()).ToList(),
                                ProductBrandOfferings = option["ProductBrandOffering"]
                                    ?.Select(pbo => new ProductBrandOffering
                                    {
                                        BrandRef = pbo["Brand"]?["BrandRef"]?.ToString(),
                                        Price = new PriceDetails
                                        {
                                            Currency = pbo["Price"]?["CurrencyCode"]?["value"]?.ToString(),
                                            Base = Convert.ToDecimal(pbo["Price"]?["Base"] ?? 0),
                                            TotalTaxes = Convert.ToDecimal(pbo["Price"]?["TotalTaxes"] ?? 0),
                                            TotalFees = Convert.ToDecimal(pbo["Price"]?["TotalFees"] ?? 0),
                                            TotalPrice = Convert.ToDecimal(pbo["Price"]?["TotalPrice"] ?? 0)
                                        },
                                        PriceBreakdowns = pbo["Price"]?["PriceBreakdown"]
                                            ?.Select(pb => new PriceBreakdown
                                            {
                                                PassengerType = pb["requestedPassengerType"]?.ToString(),
                                                Base = Convert.ToDecimal(pb["Amount"]?["Base"] ?? 0),
                                                Taxes = Convert.ToDecimal(pb["Amount"]?["Taxes"]?["TotalTaxes"] ?? 0),
                                                Total = Convert.ToDecimal(pb["Amount"]?["Total"] ?? 0)
                                            }).ToList(),
                                        Taxes = pbo["Price"]?["PriceBreakdown"]
                                            ?.SelectMany(pb => pb["Amount"]?["Taxes"]?["Tax"])
                                            ?.Select(t => new TaxDetail
                                            {
                                                TaxCode = t["taxCode"]?.ToString(),
                                                Value = Convert.ToDecimal(t["value"] ?? 0)
                                            }).ToList(),
                                        TermsAndConditionsRef = pbo["TermsAndConditions"]?["termsAndConditionsRef"]?.ToString(),
                                        TermsAndConditionsText = termsAndConditionsMap != null && pbo["TermsAndConditions"]?["termsAndConditionsRef"] != null
                                            ? termsAndConditionsMap.GetValueOrDefault(pbo["TermsAndConditions"]["termsAndConditionsRef"].ToString(), "No terms available")
                                            : "No terms available",
                                        Flights = option["flightRefs"]
                                            ?.Select(f => new FlightDetail
                                            {
                                                FlightRef = f?.ToString(),
                                                Departure = offer["Departure"]?.ToString(), // Dynamically linked
                                                Arrival = offer["Arrival"]?.ToString()    // Dynamically linked
                                            }).ToList(),
                                        FareOptions = pbo["FareOptions"] // Assuming 'FareOptions' exists in your JSON
                                            ?.Select(fare => new FareOption
                                            {
                                                FareCode = fare["FareCode"]?.ToString(),
                                                Description = fare["Description"]?.ToString(),
                                                Price = new PriceDetails
                                                {
                                                    Currency = fare["Price"]?["CurrencyCode"]?["value"]?.ToString(),
                                                    Base = Convert.ToDecimal(fare["Price"]?["Base"] ?? 0),
                                                    TotalTaxes = Convert.ToDecimal(fare["Price"]?["TotalTaxes"] ?? 0),
                                                    TotalFees = Convert.ToDecimal(fare["Price"]?["TotalFees"] ?? 0),
                                                    TotalPrice = Convert.ToDecimal(fare["Price"]?["TotalPrice"] ?? 0)
                                                }
                                            }).ToList()
                                    }).ToList()
                            }).ToList()
                    }).ToList()
            };

            return response;
        }




        // Endpoint for handling Return Flight Request
        [HttpPost("return")]
        public async Task<IActionResult> BookReturnFlight([FromBody] ReturnFlightRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                // Step 1: Map the frontend request to Travelport format
                var travelportRequest = new CatalogProduct
                {
                    CatalogProductOfferingsQueryRequest = new CatalogProductOfferingsQueryRequest
                    {
                        CatalogProductOfferingsRequest = new CatalogProductOfferingsRequest
                        {
                            Type = "CatalogProductOfferingsRequestAir",
                            MaxNumberOfUpsellsToReturn = 4,
                            ContentSourceList = new List<string> { "GDS" },
                            PassengerCriteria = new List<PassengerCriteria>
                            {
                                new PassengerCriteria
                                {
                                    Type = "PassengerCriteria",
                                    Number = request.Passengers.Adult,
                                    PassengerTypeCode = "ADT"
                                },
                                new PassengerCriteria
                                {
                                    Type = "PassengerCriteria",
                                    Number = request.Passengers.Child,
                                    PassengerTypeCode = "CHD"
                                },
                                new PassengerCriteria
                                {
                                    Type = "PassengerCriteria",
                                    Number = request.Passengers.Infant,
                                    PassengerTypeCode = "INF"
                                }
                            },
                            SearchCriteriaFlight = new List<SearchCriteriaFlight>
                            {
                                new SearchCriteriaFlight
                                {
                                    Type = "SearchCriteriaFlight",
                                    DepartureDate = request.DepartureDate,
                                    From = new Location { Value = request.ReturnDeparture },
                                    To = new Location { Value = request.ReturnDestination }
                                },
                                new SearchCriteriaFlight
                                {
                                    Type = "SearchCriteriaFlight",
                                    DepartureDate = request.ReturnDate,
                                    From = new Location { Value = request.ReturnDestination },
                                    To = new Location { Value = request.ReturnDeparture }
                                }
                            },
                            SearchModifiersAir = new SearchModifiersAir
                            {
                                Type = "SearchModifiersAir",
                                CarrierPreference = new List<CarrierPreference>
                                {
                                    //new CarrierPreference
                                    //{
                                    //    Type = "CarrierPreference",
                                    //    PreferenceType = "Include", // or "Exclude", based on your use case
                                    //    Carriers = new List<string> { "UL" } // Replace with the desired carrier codes
                                    //}
                                    //new CarrierPreference
                                    //{
                                    //    Type = "CarrierPreference",
                                    //    PreferenceType = "Exclude", // Another example
                                    //    Carriers = new List<string> { "DL", "LH" } // Replace with other carrier codes
                                    //}
                                },
                                cabinPreferences = new List<CabinPreference>
                                {
                                    new CabinPreference
                                    {
                                        Type = "CabinPreference",
                                        PreferenceType = "Permitted",
                                        Cabins = new List<string> {request.SelectedClass}
                                    }
                                }
                            }
                        }
                    }
                };

                var requestContent = JsonConvert.SerializeObject(travelportRequest);
                var client = _httpClientFactory.CreateClient();
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://api.pp.travelport.com/11/air/catalog/search/catalogproductofferings") // Replace with actual endpoint
                {
                    Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                };

                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJkaXIiLCJlbmMiOiJBMTI4Q0JDLUhTMjU2IiwianRpIjoiY3UzNWJxMWZpam9pIn0..8tlyIyEtzdy45CPZst-gaQ.Av1WNlCC0JcsDkKJGFEghVQtsBnAijGDYq6BaMt7bJAuc8A6FFvWuCnQtLQ0743MnT72m9dqwWch15Oqa9ROP8dUJjaovJqJ8Is_Dcwb77likRmIKh5G0gZ52fu1nmymxSqVR1VeMRbW8ZFeTWk_IB4eGnqn2EHFHXuVQi_jJhXYDZpsxd8uMO9Ih5xwT3H-zqt84VwkYRxmShyk_q_zLggY4apxnY2OoGK2TzhAr6e9JLgS9gpPzMme_3dg6T4NBXhXUm5X99dbsz3OBhCq0aHTSHn9ZLnbCbS-jU5bpEJmkfEtkrfKy42nZ07WjPw_Se4Zankyhkl_cGl80QR-oxN3etIQnn29rU3uJgojcbZwNwRUKxzlUG9uIpttkz9RDtMzjDWqwbBlnn6sc2TXEFx0lZsPvhQIARzb-paYqe5x-wSPmMXbDJLCz-SB-y5CY-SJ5cZsD3XHOXUIyaLVMcLFZZeeXWCBiEnxqXLgZshqUbNcwqSeYriOmssGun1NzfEMxuh3lkklbjsdBKNQBhtDvyraaraiQMjPB3VAJ2Vw85bgQRShvMwgReJ6MlaIod9ZO6s_y4S3ImzEPVZRh0Vpt-U1jM_kqa_XCJ_2jgS2kdDyHdPwMSdsc6dyJPe-yMW1C8aVwkWztCtMo5j_MD6sUrPL572pQ3ReByLR2Pj7eNXg3hq0TmYxNm773hl9JBvkAh3kfDGGuq6eCHuG8HiyZMOypiF9bMVxh2AwZWZjzOyOzd88ZHsWfWVkrC8UQrz5O1poHIt7l8I4zs13uDax3Y5Mf4LXEKT24_87qdoB_jIT8cUsPWJWZum4uAVny_nEDhhFnI7c0_GsHKlsyLO29whapxWAjvAo3m0h6l6nHwmP1JeOjLN3me21bHCd98oA2HkqWqp1D8WK_ytLEMWDbFQHsh3u6KFF40wGslgF0bF3p7PMHX_0eMqomIJz7EqQxYNC8puKBrZ37pI1RTGEoxKIaAHzfXjfSGCwbL48fBqLOr4opQS1m5NzEuF24xJPePu1p_43xm4ytI-WHX0rvPFppNEJKWci0et1ZF-xXFRQjKFLh5TJzOS8QS-UaeJtOPF5pAKYVxeLsQMDn_e_tRrRb9HUOSdxpewailzTzMnu6bR6Fv-zlDLc3RM1Bx4x8oOLQMu-rGkyhiFT9cWeTgiguF2gWpPlfF2ZjIq3wpslSFGEd2gUSHe1VQvlU9yL3TG3mL68MUmlkxvslfPQWGjJccXC814QoXtubJXU1Qfm6jzxEOub9OB1twCGYcrFSaqFuWzoAbz2Bg-Xknq4BRvGjOthTRg8XINFce5ld_WvWxNdxxhDj_S2z14ODaq8DxOk0RkzXrBRPie2AHjm3au-x9CoEUL7NvHH4W0qhren1sJHCIxl5-9o6TMq1yiPSmS5hrrucXDIxNfeODCglAgAKHQk7OCT37TYRroQ2TAq4DfO0SL4PSxnYJ8IyjaSpyTJaonofTp0guLdekRkgxRqEh0QQgLSQFCoPvVYqnp4BhrMd7hU85JU_CGjbM9Q_cBeLAtini5rDKnDyBrlZOfjmsmPhIDKEpkrbGJAnpFyZLd3snQ4odS8b5AWd0kdvz_AfMq9l5iwoxuXE2KzJSb8ndDwZPDqy2Pq4vWuyGdUCo7oL_eezzbmyEC1U1NjIPIWof6IGBE31zqJtzXWwWlafiuh78qWgTo2vRGGMjIPkCCheczIynW6H2ywGmL4WGpqlTER3ynsIAvmRyCq-j7CRMAdr4NtBEmb0QDOiXAdPvZHcaWxWUl5YLohODZBy5hmHZvRKGHzdt1kRdhwCUw9fDHscjewu8oHdxqLujlEPxJRJBpqGZEPfcXSK92NNFJ05NQZcAaJouPF-z-Xvxs8r320Hr0hbBsxkyQsgmc6Jttj99XWFhZkc1NxERQE8615HIwtUw5iyafqA4YabmYhs0PFVklCRwTKFG3wWxm37e7udhZ5bGh9HyazVF5Ur6CXGfZDePD5MqjGQF1a9fr7USi5cHvr2vfHguPcewS2aX5G71N4soeP72ZILXOWDRsIjF9XTVSZJs1F4pUADuJlsvp62umGCvtKpVWff2SQN5pV7mTmw3JvxAS76wOkvB4whHWjjJBv3yLsmyCmy0S8whAyasOFgq11bGxAJzv_ZkZOZ-folDBhYPPL332zNWiOg1cVuYDlm_6BqJym5uNdnTr5UVLa2Bg7i4dscbYqFlRfRAg6DmudrI9pSHWbVBNvIvYUnl8JWduKofXtVisCLLTbmJGMfWRTLmfhSNwvbg0nbkhd6JrVFS82CLnOOsgyBFZistBIegWm8YYgruc6LBA1OyjTAaA1CmHUEhlwUrotPAEsLk9xD9mCK-XATFs9yaMDjhqgc_4Lnlv_gFnhOs1HdNK950tddorYGf_eFcgaeuzskVh0AiPsGbdNIFNT1HBnjcyj2kXOJAs_-q1ZB2u_2X62p3qqSy3rEPBf0-1O-Wbfhri8pm_3waJJ65u5qluwikDsVZf8n1UhUhcsVOijQgWiyV0XsTV3yA9m4PvSDpqJ5trGbJH-Ifx0zES4dWXuqJofOzoSUqEJDaqSF0cM3Ls-4GwvcW9ylDdorAFGbO8h8pjyDEL3EYMucJovV2R__3At99se94AhHd1h4XdcOQbCw1-VH04.2LXfzDC6eLhnLb4q_SndhQ"); // Replace with actual token if needed
                httpRequestMessage.Headers.Add("Accept", "application/json"); // Add custom header
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                httpRequestMessage.Headers.Add("Accept-Version", "11"); // Add custom header
                httpRequestMessage.Headers.Add("Content-Version", "11"); // Add custom header
                httpRequestMessage.Headers.Add("taxBreakDown", "true"); // Add custom header
                var response = await client.SendAsync(httpRequestMessage);

                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Raw Response Body: " + responseBody);
                    return Ok(responseBody); // Return the Travelport API response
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
