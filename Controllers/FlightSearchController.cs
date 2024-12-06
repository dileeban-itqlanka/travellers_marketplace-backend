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

                var searchModifiersAir = new SearchModifiersAir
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
                };

                // Conditionally assign `connectionPreferences`
                if (request.OnewayDirectFlights)
                {
                    searchModifiersAir.connectionPreferences = new List<ConnectionPreferences>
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
                    searchModifiersAir.connectionPreferences = null; // Or handle differently if needed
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

                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJkaXIiLCJlbmMiOiJBMTI4Q0JDLUhTMjU2IiwianRpIjoia3Q2Ymk1djM3Nzd0In0..e1CtD-geJw9697E7LDfwVw.KlhM_RykWOcDZ01Lbqm1cvrnAF_pfdrEwcg-PamLkvkFJ33ViCNzs_RO7gbpFyzs8-opmpQYYhPryZ_mqNL9Kzf4tnnOk20yVZ9S14hOwiaMwVSCoTmFteZu_BPAp2NiBqJMx7kvx4DQBcfVZTNCJ0K27TmDmWMQQ-ozgWMssxSinaKrg-SiP-ZFcbvZGxlYb72H7EUDzYhbkS6AsTUs2eaHxsPB0-ealWFXyhcf48-c45Z-i4zrq8GtVJHwb1XUPEqB7i54ZmyX0oVvstRajtcyvBofsFzcl5f-zIatp3FwscYVc1eDlMx6r8pUiCW-cmuSfSCKlRUN5Ipl2m9fgPcVO3dt5QK_mTSqrImRXyqANt9Y02rNhasK56Luqkc_Q7wemrGBLJY4nQuI6D7st10h7KJSz7MACmsqbbTZecxkqlizMSTSYqzYnAAjWfeJ8GrfuGN9HAH79_AvQCMr0yOJ25Rf0T68vBbwas2KOf4vgNRNtdOs6ldnvtVUakJ59hkW-gSASLBbvFyGQ3KaHCow7DHmXqJRVeL-RJVVY6J2q7a4l7wcXlumes5MrPqoeajyHZIUOW-S1IKZ7ER_EOG1YDnTRPLFPhn3VYCMpAEggpR0xWvNGefuRg4i6E6C-X8qpoXAC8N2hTYR0GOWrlwlQVuJlD9guCbseAt-O14eI_2kfAAvcdt1h_xCN76wfHgUUj_zQXtYPfoCOGgYM-xW9qh-1oS-pD9nDtSbjKGD-ewJ6RMSxsiqzyK0NKFO8QP7V60CyFvYsC44VLEUmcEyx1JLmyjiLzca1n71xfmTnNkhawvgh0H9NM4lLiy3gh-xrS_b1z1x2oPjXYyvgHRHrFxJbJok6MFQqgzKZcqbcFy5eGAAJZaNHa2-hSPmVLhO1Y0GqZQ8W5GshoBPrOnXp2_-f31wGTAmzD7agDaixz-6uHVjTDJzcRhBkmrPOykw5N3Ya1hMrn1IVzdbHujQGYk0p79zDAdgRw6782FE2ZH7u6B8faKdz7bF3RlQ6nrBkaYexKnqK1pX3mA9jD64YiYKEe80IzNFVV1R464m2asok_j5BsOm3cGe1DUvYI49RHd0CPEt1J5lp_dg3Yzx_Nv_03n9iqpGg5wDq4NbAIH4-Md-bqpCzfqdvUX8Z3fn3_T_RdhEISEykpSWa-AVNc0TYX_IexVXfs-jXv9Pf-dqxCrm54ygXrcq1fDmZJP7yDz-Wtr6qrv9OspuEi-IYJqEpHPZuh1FnprFy7d4i4UNaoXOdoV6JRfi1GsLgEK_UfS6eLaReBMsV5V2LGaNVGWEUWBu67OaADmTfrcbYmpJrYJJFeaV_jQ-KZie3KlHk-YHYJf6iZI7dlRXe9nbC1xXbSJo9vmFZrC9vKVKfZ1OSVajoxNmkRP_AsciEQO3LISyoAUyw0HoHC_lsMU1O687fBeGIO2H6geeXeLSedTvZbpImx0OOqlfbiBCCTlD6bEKcOVR-jRBRg-SAGtQJ3UiKkRWSx5mT2e_N5dGWlru_UgC8gGCDhTfkfRwkjrPRsWyBa2t_E_leXkZyWFz7JEVGXYvQj9bEvAbXNrO2S-dTHAeAriId18xRc83-yz7awuEO9SRwwYmjYL3ZsbYWXAlZP1nnTG4cOc0Q7b9QIkqA1_R8-1gToj_90WgYt8zfcuvGcTV2n5sT5vB5RFwPisREs0_v19EgiJFE2t6sI05hlI8A3EK5S8aO1oXtzByKyUHTfFOCC6XTSrGyHh4PC_aocaCLWDc0yQ0erblxZC2fukQsIlMf-1nRPAmSIt73ff5qtn6BcvHxZT1g0Cu7LGWjyc5bjcCf2nwtAaznV0hRJjKdKiWriHZGCns9BiuuFsFzGdnZfjmljEUAgiIoykpo9IIDEqgfiQ8z9Cm-PcRo_VLr-aLnzSQ-BbZSGnX42w5CS9hM0uV7hUQY1TcYAd8lAs23_-wdecdOcZ-D8QsJ7d75Jer0pUPzoMQmuYB5RXQBh2J3KnRQAUNOecXQdYGaCJQiB2XsgDJfaqPqbjmRKAH0LmYxIacOunoqTDGqroBC7aXHIKMlGW_RwdhBN2ERxKVXxoa8YoVHjkYExms5G0JuQicG0KrH8hBULyZdO-YS2WDyCPniXuVdr46vsTKcJ__jKlHnF7u1w4qCSQgBH9AUMTVKfUt-YoOg2cXLIqerZf6IPV8qamKqKcqdUSRnSH2MFILdFeMUwa4K_6PSy2FRK-iIMAZprq-8IPftrXEVn7aF-L_aLlMJDt1v0CHLIFglpn4St9uwMIXZ75nVklLC5UikObJkeCkwdiF5OQVjiPbjju7F3UqifWS592T2m8EEMiBgfiJyM6fCuZhnFBCGGDOAYDVTk9zyRYeq5Tn7jIn6DgepLOEDoo12R0dDoTsMQ0Kka_0sAYcU53jnykrZFO6UhAJDndSvNL1PI39TPFcVq8nfDsIC5j0ikSIuYXQXAju96r2JpRF1XHesRhP8UaoxF58Sz7XTCyOaOpTXB_E496C6OhjP4r8CgnmIWYnKmupM-KO8iieRum0DMCaiRQKKHq05HGVwCMPH9jyg9Wf9gH5pwsSRVh5iNcVx5fA02RXpoYLLhP1thDBzt8nYPF_L-vAvr6RhjoRFmfIO2yNBomKY48bhEc5KfScl5ckLsTjv5ZigZM.HIkOHb2AQk1djnbzs7Fe4Q");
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
                    //var simplifiedResponse = MapToCatalogProductOfferingsResponse(apiResponse); // Call your mapping function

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
