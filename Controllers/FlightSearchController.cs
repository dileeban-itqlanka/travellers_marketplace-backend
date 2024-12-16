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
using Microsoft.Extensions.Caching.Memory;


namespace ITQLankaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlightSearchController : Controller
    {

        private readonly CatalogService _catalogService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IDistributedCache _distributedCache;
        private readonly IMemoryCache _cache;



        public FlightSearchController(CatalogService catalogService, IHttpClientFactory httpClientFactory, IDistributedCache distributedCache, IMemoryCache cache)
        {
            _catalogService = catalogService;
            _httpClientFactory = httpClientFactory;
            _distributedCache = distributedCache;
            _cache = cache;
        }

        [HttpPost("one-way")]
        public async Task<IActionResult> BookOneWayFlight([FromBody] FlightRequest request, [FromHeader(Name = "Authorization")] string authorizationHeader)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Extract the token from the request header
            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
            {
                return BadRequest("Invalid or missing Authorization header.");
            }

            var token = authorizationHeader.Replace("Bearer ", string.Empty);


            string cacheKey = $"FlightRequest_{request.OnewayDeparture}_{request.OnewayDestination}_{request.OnewayDepartureDate}_{request.OnewayFlexibility}_{request.OnewayDirectFlights}_{request.Passengers}_{request.SelectedClass}_{request.DepartureDate}";

            // Check if the response is already cached
            if (_cache.TryGetValue(cacheKey, out string cachedResponse))
            {
                return Ok(cachedResponse); // Return the cached response
            }

            try
            {

                var searchModifiersAir = new SearchModifiersAir
                {
                    Type = "SearchModifiersAir",
                    CabinPreferences = new List<CabinPreference>
                    {
                        new CabinPreference
                        {
                            Type = "CabinPreference",
                            PreferenceType = "Permitted",
                            Cabins = new List<string> { request.SelectedClass }
                        }
                    }
                };
                // Conditionally assign `connectionPreferences`
                if (request.OnewayDirectFlights)
                {
                    searchModifiersAir.ConnectionPreferences = new List<ConnectionPreferences>
                    {
                        new ConnectionPreferences
                        {
                            Type = "ConnectionPreferencesAir",
                            FlightType = new FlightType
                            {
                                Type = "FlightType",
                                ConnectionType = "NonStopDirect",
                                ExcludeInterlineConnectionsInd = true
                            }
                        }
                    };
                }
                else
                {
                    searchModifiersAir.ConnectionPreferences = null; // Or handle differently if needed
                }

                // Use the `searchModifiersAir` object in the main request:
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
                                new PassengerCriteria { Type = "PassengerCriteria", Number = request.Passengers.Infant, PassengerTypeCode = "INF" },
                                new PassengerCriteria { Type = "PassengerCriteria", Number = request.Passengers.Student, PassengerTypeCode = "STU" }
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
                            SearchModifiersAir = searchModifiersAir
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
                httpRequestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authorizationHeader.Replace("Bearer ", ""));
                //httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJkaXIiLCJlbmMiOiJBMTI4Q0JDLUhTMjU2IiwianRpIjoiYzdiY29ub2xtYWNvIn0..fi2b-1vL2sXcgWS8MZwqpQ.HZCWPplDUCE8lcvC1qxtI8UKTjtUhmyEAz1l57U7Ifw5zu3Psb5HzzSTu1weNz6-vweXXLr-Wf7R0kqhfIt6RJv9fUu1NcW4pmA8p3tHeOk-GvieYOZzV9ztrN-BtrH24YYvvQSRNr7GofWlsZNZMhtufzFULq0CrT3LSz-PfnW3sLgEVFQVN20YU9mJdYVWoUSogHpejDDv14taE4CKVNuNuK0X3PlQIxMs0IDYsSXjIwcVWwTbcdM2B5l9p7q9GO3ZsI28_3VMtYabt2KrcPx87Kfisk12N9f2UC3M-6GOaW1nC5wCvJGMTfbxXnzvN7vDqper1VcUwXzRB3OJY-16mF7VjHeoTxQ1IkzwY3fFEvbHhykXN0Gf9TkBxAUGbq1PxSSq4Z1BdD4hEPIw0ULkvlgBuQyyHlsQaGpGWLi7Oc_DkmPhmr69hB50Ooumak_xQQfYkbIJS8mXr_-keAO3OIGFwqNC_q92KEjelonDXwqB48LXC3eIpc4EbXXtnEKDMqx2TAdQ7IzG6BS9aS6PopnVs4G4ou9XMLShy5hQn8rLrjvj2ZUkhXnfGlOcdmHYvUxzFjdgM2G_bJ1Q2AtXPH5s6uVHkrnoZx2yUxOu9V7muTIkOR6IpAjOhSGeWHR-wyOcuRgXtb-Qq9G8cYy_U09-_4XH10tKy9j6nBmTwDLoROAqwkugqsgLJNyfYNF5GlsT3LUxB6b--eGgi_UFzHY097-uPNRVx3pFhWQNDM-3BVjo-v5AVBunKJHJ1ZRcWRgVEDsAEa3jA5y3Z1Y0jx1sW4d-EXs-lKSVCImG2GrnYyCFZ1GWQAF4HWpujA_ACNGO7vNWHT0ETP2dRv4eTn-Yc_YrHJWlFq0Cz7jXPW0dLNxsKtUsCLbS90hBYZZxJKGdkfhdh2VUWm5sXuI0ZhwYclt1gDoecQ6gHslVoYwFSLOmat7CU_dRoxL-IXSi56VlByqnEW-BlZztd7bKUs_JX50GiaQWCb4TMsHEQLWxdJDLNUVU2j_iEMr9W7fulK6RXYReSqmfSIZ9oHnxOsWETnCMXqAVumde_Fgmv-6ufmzOgZun2t7TQqZ8n7sSi8wVxkEMhQ-qWEpSdm2Q7sHzTcvI6OGKG6vVYMAwHIUfXXQUM1g0IvinExtp8MSaXZNlSJgrub0y19X5mp98ZtJiOFppzyVGHFPIRCAq552KroWfoHVzDly-3igcnTFgCt5asSz-zjSIQN2Au03xbKhQpEZ6SyZquANo_TxwkJZhPo-kroAHhXFGkcJ74F2n4XJDDhULIZshmOydKVkhuL5H8mY0WBp95_rCZwFYIx7E0sOK63eALMWsfCPCd9uAc24P5SRIDllMhwxyhLHxl4Y0-P93o7BAkBt4hFnClVhW-pCYkVVK2qHhpAz_lTv0t7XYX51GUIRd7pA6JPQKJm1WQZKt-_zXCyvCyv-XPWlfuVY2o7J5fM9xKxXVgnjFkygGL6n7c2_yc_jyZ6qmh2sFN3Cifq4EpZawTzwCrqrV_Z3Ti5tTI_cyazr5VWnJg8Huii4sn2IZFiMhNiMa0m0j5F-gDqtNQL-hUeM2lKJ2ELREx6-dpL34lTuxvNY42W6Tc4oYbW6i6O_vjRbdg4C-tJsRpLsUYBHtOwN_vJJliY7u1bBSlBTJgxK_1n9llxR7H2VvEMOjRsjvPE6vYEwdIy0rtGeHDlUCCLisSZ3oa4OHQ-pXPlFtoTaKOpEiLEjwv_WHbiTbrudGs3o-9Rp3tfyjtmAmEo7ojdZrv94pQIDgmqn36QyESuXVHMrNjsN7eq-WSnzgVyU9OvxfA36oP7XMVHBW5AMMHiNaTHEc7lemC1MWDDgQjGtBThNE9Tne7RmrOEv4F5Jg7hKMmk_EKJEs0AUkYmVHg0Vedsfhz89woprVyI3aGDzJQAGKVXZye4sBKQTlQ0rkzho2bC5ER2STu7xXYG4jZzqhRg3yIqaN9BAtMNUU5-S3IwEeIPXNEbdhAX_ACjUKMqDxgyv6HUD1lJQfZSOnp2-iq1XhmZB2Jbf5fLB0wl79XCga915ZbMj3AREHfG18okDjBuObzVmTSpVw3MHNppWfGfMs1x3m2EthAXMcndtoIXzqV-bwoh-jewUHYRT4JhzVE9f4Nt8EbEtvTUMajheIoW_XUlEsckjhi58cPl8itlb7oxkFAzSY0LvmRZdG5AeYqccEausV_2YWFJFwBIqKnNE6uPKtOZQnfj8OZgyc1LxGT_7tuWx5ipbOY0D4sWBcviRXc-TZEZWQ4XGuf210cURgTOsqtF04RnI_zZj-LhOsc84pEBFkpwtF4ldTmOtTpg_esOQIcyXPXYv7OlW5dDLswqoTJEY0XGvP4pKLy6nYToFyRLJa6PlNi8XA1QfSVXVmGsS86Lntao_cb3UNyOW638N_Qale-u6564T4WYzq12Qfc2M4TB4l8uSpT-rnkI_prpnMoDDHVcCmDanRCtV0S3VCrTAlsBtXfBRmhRQ8HvBWw24rc3sGf1Dre5rrNdomY8swvLmrkSh4zLWEuzbCAmu9jELjAFrdLs0q0CJQ-aTuHOxWnT5gfMjHla6-D5cPX1X6Zdf_AB-ArzBAS-M-_YbhWp6oyv_Khzt4iSyhhZAznQd8e1eJRssqKxW00IviHpHFrRsx8_OzxWI.Dca-_exZvU94ZEPIs556Sg");
                httpRequestMessage.Headers.Add("Accept", "application/json");
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                httpRequestMessage.Headers.Add("taxBreakDown", "true");

                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(10)) // Reset expiration time on access
                    .SetAbsoluteExpiration(TimeSpan.FromHours(1));  // Absolute expiration after 1 hour
                    _cache.Set(cacheKey, responseBody, cacheOptions); // Cache the response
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
                                CabinPreferences = new List<CabinPreference>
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

                // Make the API call
                var client = _httpClientFactory.CreateClient();
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://api.pp.travelport.com/11/air/catalog/search/catalogproductofferings")
                {
                    Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                };

                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJkaXIiLCJlbmMiOiJBMTI4Q0JDLUhTMjU2IiwianRpIjoiaXQ3ODRjYWJyZWZwIn0..ZBZ5fkX2DTvGkmexP-4uRw.oUTznM-vHoZPpF9l2KCGJsa9qAuVWYpRqCDb_4f1r6oXcLC3BbbOIA8uI2Kw5Jd69Zbq-_7s8-M1Dzdrjn1k4cU1wLhshzQH_qdftsmLPbcp8TcGGAmAROK1FSezwn-Sz0X5N5yJ0YMo5rH6ZH-uZgdYDR5iEhJ0IIrMFLISx4ic0R_QyB-9VvyeiOtixn4Q-Hy7Kv7rVBv81CD-kDbgL3jl3lRs3hrGNpiWBcZWLAv0NjYxV2_QAS91NjSXVZX2F-veHAeqR_e9bC1pBVENVy22vy0ln0RRNQPiDrthCO2Qzl4SZTfjRJiJz7hvhiAawL4qrG227_QxUqb889F2TegX45el03rerd7TvWQCf0ivwJgoYvFYVYnvGjwKz6Og_drbEHTu4dN5glP32aVi7JH6p7JxhwZwl8FrTyH04PSgFO0eZMJRvq50a0HgwSNG2BgEGcrzlgXYarak6ws6qzewdSGcCmh1QSxLmcRQAun3o1atLKScekakNyN9gTH3ekBWzXdL6wCrNpe3jVi5JTirn1EFufEl2ZsioXiUfnNrTibN8CTnDcKj08gsftF8p4JYoAf3CI2pDPWoQ5q1ywYS46BlP23YTR5ZVF7KPmqetzXTAc_eZRiAdU08ffW9yUiRWrAsPSzBZgG1j4gMNq8-BKzjc0vNGm6x3KG8cI0fFoLckMH49E4iQeuIKUm6he7WlBEb5SnkO4VR4tyv8IR0AxZ5nSrJ9J4Olt8JEZf3yJQvyBdshkU_A53LlQFDxDIf-xTfQoTF-y9u8KrEKLzu_v3IBrRa8NJn2KkY1HsdEJS_eGV2bWFb_NhZ31YJY_hCtP-oC8jmat0GzIg5u3mopOiLU_e6CuGAkNadESEsgx0FhOYOng548O2OPoFJCUL2JC2_-Y10hiyuohdiFwYX2rrv0WIwRrC6XWjR_7DAeWXVvyPTetR4uukFworL9LZov3Ec5XHLN6kHwEVdEvXvaZhps0zfkMjU7MsirXXXr98oJh6xL5sCDOvz_FdeVOD4COC3LExGgfSetXXThxZrkhd6PNZeCg2KPRPjHXHTGgvOib613k4cWJjxyOfQO-yg6IpGKi7Rq8a1pPS9f5dvWKIadYiq9mBn7qbLkOTy6_mEbMek5t4BxyfYz_iPwCj8z1dP8lAWUkwxx4q4OMAuJom0hvfrA8CySKuTEtf-LYO61RU0b0uCeBc82co0URw7SMQTFDacVgTyv0QDIjGmeuYghimBAjmGxIrjSOPrDlC7V3AlKMnG7pRLKmR86rco5niaacdDwkh-ouZW5C0mUVSi--WVblTRRWNCeSg3vbOE44scWxAJLAte2KqNfwPdF7vR1TwkZPqsHSQTd2KyejyYPFGiHcxmEvC539_p9CUbgugNDTJxHti_Q6PUwZfApSByENgfb7sZBVDR3NTkkrhDsalwZtC_mSz6Tl9myzRr-FxA6G3s9NhSy2Nra5vT9hj4Y9FQQ-GhxuiMO8zqPwKHYoQUVlwgHJNHcW3nLkuP-J5SlLu2Qdxaiyy_8cy5U8cfyb_RY6A7JfKmWF9eog5SYaN7_-zszpKiE_UGeFkENrN-UPjGQKvc8EdYFZsPLhlywAVGSw1OS7bcJB3BhTFvbLgk4k3u5u17EEB3eJLyU_7sZM00O7qe3qXfVhZBhfn4KIgTng36g_99JizdYJDSezeqvxDdz9aQQ8crobY6ct8bMdOJn3K51qRQhB-bFwg7KQV3Brx0UqK7ODukjgK2h_2dQH-VOpmw4PoEve-zqKWrwCk_1XfhhrvLCeT6MTziy5l9hRey60pgC7hgKzmOgPNxGBEhbbDXWBOdcHs5MF3U3ceQgE3sEaXmTEtuqUARpPbDJ7HChVYmNZRgvw5dH3jIx_qGvMjhKiYXxf7FzG5IZSta2S2c3a3VXXBoGmCy5mZV2QDNl_DD9UnjRyRIonCp_9jrFjUbasaAqcpoQrfzjfD0z8Qe3VGzrACo4updqiLAZ1x5azJiOQhCDMrPUXEKzDr4o_9tTNGsjT4KeyrF2rU-d5xUiR1RxAbjETru6wq3FeaqjFZYnYirBpmuIsHMEYmJpMW30w_iiIqgxJRfXXJ_1JQeFE7E5OvQ1uTuE8zvyy-fEvBc5q3HpXcV1B0nJgjdhHQQkXp-Ts_prc4h9R06jcvG4RDRqWJTDvWP9DiGuu5dSj9JBBLe-CqcBELCqbbURq2auVUk6oVPzEPLf5wm54-OrLID8qeX1XA2lxROLQ9DTfOBrAHbC_2zu2MtM4ejhMzXORWIGUh0qLglTbYWaYacoX6IwtI17kv7ra4xyDoj3Qduvxfghh7Cf9YcvWfH5TzAmjkCmzqCqPwUcwy7LI0cI9pFZnYnsET8Z-stLi9wyx4P1_gHdCqI41dr-ivo_F_TiILz5UITq5XPp0OynyA19Iob1IY9U2yv3t1jZBfuSxcj7ltTZBCbs9IB3TKAS4LU8PTlRGGLngYKlqYrxy3DTTMHHM93UolSuZWuCFme1mIGSM6yPFFiNCliIJm9Ocydx8qTVCp2NLc-w5LgEtzDFXtREz_RlJumSTw6iR0zZfQoTJyH1Y8O_Ch-wbiRROHbfDXoIu33mHZLzLi6haksmrbcIIIcEVWjMUWqEYZ-ilIegw4DpS8bXnHUneMfWwqfgwk.rgQlu0St00NX8IIGNCWdlA");
                httpRequestMessage.Headers.Add("Accept", "application/json");
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                httpRequestMessage.Headers.Add("taxBreakDown", "true");

                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var apiResponse = JObject.Parse(responseBody);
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
