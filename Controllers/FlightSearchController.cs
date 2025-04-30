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
using ITQLankaAPI.Data;
using Microsoft.EntityFrameworkCore;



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
        List<CatalogProductOffering> sequenceOneOfferings = new List<CatalogProductOffering>();
        List<CatalogProductOffering> sequenceTwoOfferings = new List<CatalogProductOffering>();
        private string IdentifierValue;
        private readonly DBContext _context;



        public FlightSearchController(CatalogService catalogService, IHttpClientFactory httpClientFactory, IDistributedCache distributedCache, IMemoryCache cache, DBContext context)
        {
            _catalogService = catalogService;
            _httpClientFactory = httpClientFactory;
            _distributedCache = distributedCache;
            _cache = cache;
            _context = context;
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

            string passengerDetails = JsonConvert.SerializeObject(request.Passengers);
            string cacheKey = $"FlightRequest_{request.OnewayDeparture}_{request.OnewayDestination}_{request.OnewayDepartureDate}_{request.OnewayFlexibility}_{request.OnewayDirectFlights}_{passengerDetails}_{request.SelectedClass}_{request.DepartureDate}";

            // Fetch user preference from the database
            var userPreference = await _context.UserPreferences.FirstOrDefaultAsync();

            if (userPreference == null)
            {
                return NotFound("User preferences not found.");
            }

            // Extract contentType from the user preferences
            // Initialize the variable so it's not 'unassigned'
            List<string> contentSourceList = new List<string>();

            string contentType = userPreference.ContentType;

            if (contentType == "COMBINED")
            {
                contentSourceList = new List<string> { "NDC", "GDS" };
            }
            else
            {
                contentSourceList = new List<string> { contentType };
            }


            // Check if the response is already cached

            if (_cache.TryGetValue(cacheKey, out var cachedResponse))  // ✅ No type mismatch
            {
                return Ok(cachedResponse);
            }


            try
            {

                var searchModifiersAir = new SearchModifiersAir
                {
                    Type = "SearchModifiersAir",
                    CabinPreference = new List<CabinPreference>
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
                            MaxNumberOfUpsellsToReturn = 0,
                            OffersPerPage = 100,
                            ContentSourceList = contentSourceList, // Pass contentType here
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
                                    From = new Location
                                {
                                    Value = request.OnewayDeparture,
                                    CityOrAirport = "Airport Only" // Set dynamically if needed
                                },
                                To = new Location
                                {
                                    Value = request.OnewayDestination,
                                    CityOrAirport = "Airport Only" // Set dynamically if needed
                                }
                                }
                            },
                            SearchModifiersAir = searchModifiersAir,
                            CustomResponseModifiersAir = null
                        }
                    }
                };

                var requestContent = JsonConvert.SerializeObject(travelportRequest);
                var client = _httpClientFactory.CreateClient();
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://api.pp.travelport.com/11/air/catalog/search/catalogproductofferings")
                {
                    Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                };
                httpRequestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authorizationHeader.Replace("Bearer ", ""));
                //httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJkaXIiLCJlbmMiOiJBMTI4Q0JDLUhTMjU2IiwianRpIjoiYzdiY29ub2xtYWNvIn0..fi2b-1vL2sXcgWS8MZwqpQ.HZCWPplDUCE8lcvC1qxtI8UKTjtUhmyEAz1l57U7Ifw5zu3Psb5HzzSTu1weNz6-vweXXLr-Wf7R0kqhfIt6RJv9fUu1NcW4pmA8p3tHeOk-GvieYOZzV9ztrN-BtrH24YYvvQSRNr7GofWlsZNZMhtufzFULq0CrT3LSz-PfnW3sLgEVFQVN20YU9mJdYVWoUSogHpejDDv14taE4CKVNuNuK0X3PlQIxMs0IDYsSXjIwcVWwTbcdM2B5l9p7q9GO3ZsI28_3VMtYabt2KrcPx87Kfisk12N9f2UC3M-6GOaW1nC5wCvJGMTfbxXnzvN7vDqper1VcUwXzRB3OJY-16mF7VjHeoTxQ1IkzwY3fFEvbHhykXN0Gf9TkBxAUGbq1PxSSq4Z1BdD4hEPIw0ULkvlgBuQyyHlsQaGpGWLi7Oc_DkmPhmr69hB50Ooumak_xQQfYkbIJS8mXr_-keAO3OIGFwqNC_q92KEjelonDXwqB48LXC3eIpc4EbXXtnEKDMqx2TAdQ7IzG6BS9aS6PopnVs4G4ou9XMLShy5hQn8rLrjvj2ZUkhXnfGlOcdmHYvUxzFjdgM2G_bJ1Q2AtXPH5s6uVHkrnoZx2yUxOu9V7muTIkOR6IpAjOhSGeWHR-wyOcuRgXtb-Qq9G8cYy_U09-_4XH10tKy9j6nBmTwDLoROAqwkugqsgLJNyfYNF5GlsT3LUxB6b--eGgi_UFzHY097-uPNRVx3pFhWQNDM-3BVjo-v5AVBunKJHJ1ZRcWRgVEDsAEa3jA5y3Z1Y0jx1sW4d-EXs-lKSVCImG2GrnYyCFZ1GWQAF4HWpujA_ACNGO7vNWHT0ETP2dRv4eTn-Yc_YrHJWlFq0Cz7jXPW0dLNxsKtUsCLbS90hBYZZxJKGdkfhdh2VUWm5sXuI0ZhwYclt1gDoecQ6gHslVoYwFSLOmat7CU_dRoxL-IXSi56VlByqnEW-BlZztd7bKUs_JX50GiaQWCb4TMsHEQLWxdJDLNUVU2j_iEMr9W7fulK6RXYReSqmfSIZ9oHnxOsWETnCMXqAVumde_Fgmv-6ufmzOgZun2t7TQqZ8n7sSi8wVxkEMhQ-qWEpSdm2Q7sHzTcvI6OGKG6vVYMAwHIUfXXQUM1g0IvinExtp8MSaXZNlSJgrub0y19X5mp98ZtJiOFppzyVGHFPIRCAq552KroWfoHVzDly-3igcnTFgCt5asSz-zjSIQN2Au03xbKhQpEZ6SyZquANo_TxwkJZhPo-kroAHhXFGkcJ74F2n4XJDDhULIZshmOydKVkhuL5H8mY0WBp95_rCZwFYIx7E0sOK63eALMWsfCPCd9uAc24P5SRIDllMhwxyhLHxl4Y0-P93o7BAkBt4hFnClVhW-pCYkVVK2qHhpAz_lTv0t7XYX51GUIRd7pA6JPQKJm1WQZKt-_zXCyvCyv-XPWlfuVY2o7J5fM9xKxXVgnjFkygGL6n7c2_yc_jyZ6qmh2sFN3Cifq4EpZawTzwCrqrV_Z3Ti5tTI_cyazr5VWnJg8Huii4sn2IZFiMhNiMa0m0j5F-gDqtNQL-hUeM2lKJ2ELREx6-dpL34lTuxvNY42W6Tc4oYbW6i6O_vjRbdg4C-tJsRpLsUYBHtOwN_vJJliY7u1bBSlBTJgxK_1n9llxR7H2VvEMOjRsjvPE6vYEwdIy0rtGeHDlUCCLisSZ3oa4OHQ-pXPlFtoTaKOpEiLEjwv_WHbiTbrudGs3o-9Rp3tfyjtmAmEo7ojdZrv94pQIDgmqn36QyESuXVHMrNjsN7eq-WSnzgVyU9OvxfA36oP7XMVHBW5AMMHiNaTHEc7lemC1MWDDgQjGtBThNE9Tne7RmrOEv4F5Jg7hKMmk_EKJEs0AUkYmVHg0Vedsfhz89woprVyI3aGDzJQAGKVXZye4sBKQTlQ0rkzho2bC5ER2STu7xXYG4jZzqhRg3yIqaN9BAtMNUU5-S3IwEeIPXNEbdhAX_ACjUKMqDxgyv6HUD1lJQfZSOnp2-iq1XhmZB2Jbf5fLB0wl79XCga915ZbMj3AREHfG18okDjBuObzVmTSpVw3MHNppWfGfMs1x3m2EthAXMcndtoIXzqV-bwoh-jewUHYRT4JhzVE9f4Nt8EbEtvTUMajheIoW_XUlEsckjhi58cPl8itlb7oxkFAzSY0LvmRZdG5AeYqccEausV_2YWFJFwBIqKnNE6uPKtOZQnfj8OZgyc1LxGT_7tuWx5ipbOY0D4sWBcviRXc-TZEZWQ4XGuf210cURgTOsqtF04RnI_zZj-LhOsc84pEBFkpwtF4ldTmOtTpg_esOQIcyXPXYv7OlW5dDLswqoTJEY0XGvP4pKLy6nYToFyRLJa6PlNi8XA1QfSVXVmGsS86Lntao_cb3UNyOW638N_Qale-u6564T4WYzq12Qfc2M4TB4l8uSpT-rnkI_prpnMoDDHVcCmDanRCtV0S3VCrTAlsBtXfBRmhRQ8HvBWw24rc3sGf1Dre5rrNdomY8swvLmrkSh4zLWEuzbCAmu9jELjAFrdLs0q0CJQ-aTuHOxWnT5gfMjHla6-D5cPX1X6Zdf_AB-ArzBAS-M-_YbhWp6oyv_Khzt4iSyhhZAznQd8e1eJRssqKxW00IviHpHFrRsx8_OzxWI.Dca-_exZvU94ZEPIs556Sg");
                httpRequestMessage.Headers.Add("Accept", "application/json");
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "E41F154B-04FC-46AD-9089-011C0C9C4089");
                httpRequestMessage.Headers.Add("taxBreakDown", "true");
                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var searchResults = JsonConvert.DeserializeObject<CatalogProductOfferingsResponseWrapper>(responseBody);

                    if (searchResults != null)
                    {
                        ProcessCatalogProductOfferings(searchResults, contentType);

                        //var processedResponse = new
                        //{
                        //    SequenceOneOfferings = sequenceOneOfferings,
                        //    IdentifierValue
                        //};
                        var processedResponse = new
                        {
                            SequenceOneOfferings = sequenceOneOfferings,
                            SequenceTwoOfferings = sequenceTwoOfferings,
                            IdentifierValue
                        };

                        var cacheOptions = new MemoryCacheEntryOptions()
                            .SetSlidingExpiration(TimeSpan.FromMinutes(10))
                            .SetAbsoluteExpiration(TimeSpan.FromHours(1));

                        // Cache the processed response
                        _cache.Set(cacheKey, processedResponse, cacheOptions);

                        return Ok(processedResponse);
                    }
                    return Ok(responseBody);
                }
                else
                {
                    Console.WriteLine("Raw Error Response: " + responseBody);
                    return StatusCode((int)response.StatusCode, $"Error from Travelport: {responseBody}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        public void ProcessCatalogProductOfferings(CatalogProductOfferingsResponseWrapper Results, string contentType)
        {
            // Extract contentType from the user preferences
            var searchResults = Results.Response;

            if (searchResults?.Result?.Type == "Result")
            {
                Console.WriteLine("Raw data: ", searchResults);
                var catalogProductOfferings = searchResults.CatalogProductOfferings?.CatalogProductOffering ?? new List<CatalogProductOffering>();
                var transactionId = searchResults.TransactionId;
                var identifier = searchResults.CatalogProductOfferings?.Identifier?.Value;
                var brandReferenceList = searchResults.ReferenceList?.ElementAtOrDefault(3)?.Brand ?? new List<Brand>();
                var referenceTermsList = searchResults.ReferenceList?.ElementAtOrDefault(2)?.TermsAndConditions ?? new List<TermsAndConditions>();
                var referenceProductList = searchResults.ReferenceList?.ElementAtOrDefault(1)?.Product ?? new List<Product>();
                var referenceFlightList = searchResults.ReferenceList?.ElementAtOrDefault(0)?.Flight ?? new List<FlightDetail>();


                var carriers = new List<string>();
                foreach (var catalogProductOffering in catalogProductOfferings)
                {

                    var productBrandOptions = catalogProductOffering.ProductBrandOptions;
                    if (contentType == "GDS")
                    {
                        foreach (var option in productBrandOptions)
                        {
                            if (option.FlightRefs != null && option.FlightRefs.Count > 0)
                            {
                                var referenceListFlight = searchResults.ReferenceList?.FirstOrDefault()?.Flight ?? new List<FlightDetail>();
                                option.FlightRefsDetails = option.FlightRefs
                                  .Select(refId => referenceListFlight.FirstOrDefault(flight => flight.Id == refId))
                                  .Where(flight => flight != null)
                                  .ToList();
                                foreach (var flight in option.FlightRefsDetails)
                                {
                                    var carrierName = flight.OperatingCarrierName ?? flight.Carrier ?? "Unknown Carrier";
                                    if (!carriers.Contains(carrierName))
                                    {
                                        carriers.Add(carrierName);
                                    }
                                }
                            }
                        }
                    }
                    else if (contentType == "NDC")
                    {
                        // Loop through ProductBrandOptions
                        foreach (var option in productBrandOptions)
                        {
                            var productReff = option.ProductBrandOffering ?? new List<ProductBrandOffering>();

                            foreach (var brandOffering in productReff)
                            {
                                if (brandOffering.Product != null)
                                {
                                    foreach (var product in brandOffering.Product)
                                    {
                                        var matchedProduct = referenceProductList.FirstOrDefault(prod => prod.Id == product.ProductRef);
                                        product.ProductRef = matchedProduct?.Id;

                                        // Now, check the FlightSegment
                                        if (matchedProduct.FlightSegment != null)
                                        {
                                            foreach (var segment in matchedProduct.FlightSegment)
                                            {
                                                string flightRef = segment.Flight?.FlightRef;
                                                if (!string.IsNullOrEmpty(flightRef))
                                                {
                                                    // Find matching flight details
                                                    var matchedFlight = referenceFlightList.FirstOrDefault(f => f.Id == flightRef);
                                                    if (matchedFlight != null)
                                                    {
                                                        option.FlightRefsDetails.Add(matchedFlight);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }else if(contentType == "COMBINED")
                    {
                        // Loop through ProductBrandOptions
                        foreach (var option in productBrandOptions)
                        {
                            var productReff = option.ProductBrandOffering ?? new List<ProductBrandOffering>();

                            foreach (var brandOffering in productReff)
                            {
                                if (brandOffering.ContentSource == "GDS")
                                {
                                    if (brandOffering.Product != null)
                                    {
                                        foreach (var product in brandOffering.Product)
                                        {
                                            var matchedProduct = referenceProductList.FirstOrDefault(prod => prod.Id == product.ProductRef);
                                            product.ProductRef = matchedProduct?.Id;

                                            // Now, check the FlightSegment
                                            if (matchedProduct.FlightSegment != null)
                                            {
                                                foreach (var segment in matchedProduct.FlightSegment)
                                                {
                                                    string flightRef = segment.Flight?.FlightRef;
                                                    if (!string.IsNullOrEmpty(flightRef))
                                                    {
                                                        // Find matching flight details
                                                        var matchedFlight = referenceFlightList.FirstOrDefault(f => f.Id == flightRef);
                                                        if (matchedFlight != null)
                                                        {
                                                            option.FlightRefsDetails.Add(matchedFlight);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                else if(brandOffering.ContentSource == "NDC")
                                {
                                    if (brandOffering.Product != null)
                                    {
                                        foreach (var product in brandOffering.Product)
                                        {
                                            var matchedProduct = referenceProductList.FirstOrDefault(prod => prod.Id == product.ProductRef);
                                            product.ProductRef = matchedProduct?.Id;

                                            // Now, check the FlightSegment
                                            if (matchedProduct.FlightSegment != null)
                                            {
                                                foreach (var segment in matchedProduct.FlightSegment)
                                                {
                                                    string flightRef = segment.Flight?.FlightRef;
                                                    if (!string.IsNullOrEmpty(flightRef))
                                                    {
                                                        // Find matching flight details
                                                        var matchedFlight = referenceFlightList.FirstOrDefault(f => f.Id == flightRef);
                                                        if (matchedFlight != null)
                                                        {
                                                            option.FlightRefsDetails.Add(matchedFlight);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    var productBrandOfferings = catalogProductOffering.ProductBrandOptions;

                    foreach (var brandOffering in productBrandOfferings)
                    {
                        var brandReff = brandOffering.ProductBrandOffering ?? new List<ProductBrandOffering>();

                        foreach (var brand in brandReff)
                        {
                            if (brand.Brand != null)
                            {
                                var brandmapref = brand.Brand.BrandRef ?? "b0";
                                var matchedBrand = brandReferenceList.FirstOrDefault(b => b.Id == brandmapref);
                                brand.Brand.BrandRef = matchedBrand?.Id ?? brandmapref;

                                if (matchedBrand != null)
                                {
                                    brand.BrandDetail.Add(matchedBrand);
                                }
                            }

                            if (brand.TermsAndConditions != null)
                            {
                                var termsRef = brand.TermsAndConditions.TermsAndConditionsRef ?? "";
                                var matchedTerm = referenceTermsList.FirstOrDefault(term => term.Id == termsRef);
                                brand.TermsAndConditions.TermsAndConditionsRef = matchedTerm?.Id ?? termsRef;
                                if (matchedTerm != null)
                                {
                                    brand.TermsAndConditionDetail.Add(matchedTerm);
                                }
                            }

                            if (brand.Product != null && brand.Product.Count > 0)
                            {
                                foreach (var productId in brand.Product)
                                {
                                    var matchedProduct = referenceProductList.FirstOrDefault(prod => prod.Id == productId.ProductRef);
                                    productId.ProductRef = matchedProduct?.Id ?? productId.ProductRef;
                                    if (matchedProduct != null)
                                    {
                                        brand.ProductDetail.Add(matchedProduct);
                                    }
                                }
                            }
                        }
                    }

                    if (catalogProductOffering.Sequence == 1)
                    {
                        sequenceOneOfferings.Add(catalogProductOffering);
                    }
                    else if (catalogProductOffering.Sequence == 2)
                    {
                        sequenceTwoOfferings.Add(catalogProductOffering);
                    }
                    IdentifierValue = identifier;
                }
            }
        }


        [HttpPost("return")]
        public async Task<IActionResult> BookReturnFlight([FromBody] ReturnFlightRequest request, [FromHeader(Name = "Authorization")] string authorizationHeader)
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
            string passengerDetails = JsonConvert.SerializeObject(request.Passengers);
            string cacheKey = $"FlightRequest_{request.ReturnDeparture}_{request.ReturnDestination}_{request.ReturnDepartureDate}_{request.ReturnReturnDate}{request.ReturnFlexibility}_{request.ReturnDirectFlights}_{passengerDetails}_{request.SelectedClass}_{request.DepartureDate}_{request.ReturnDate}";

            var userPreference = await _context.UserPreferences.FirstOrDefaultAsync();

            if (userPreference == null)
            {
                return NotFound("User preferences not found.");
            }

            // Extract contentType from the user preferences
            List<string> contentSourceList = new List<string>();

            string contentType = userPreference.ContentType;

            if (contentType == "COMBINED")
            {
                contentSourceList = new List<string> { "NDC", "GDS" };
            }
            else
            {
                contentSourceList = new List<string> { contentType };
            }

            if (_cache.TryGetValue(cacheKey, out var cachedResponse))  // ✅ No type mismatch
            {
                return Ok(cachedResponse);
            }
            try
            {

                var searchModifiersAir = new SearchModifiersAir
                {
                    Type = "SearchModifiersAir",
                    CabinPreference = new List<CabinPreference>
                    {
                        new CabinPreference
                        {
                            Type = "CabinPreference",
                            PreferenceType = "Permitted",
                            Cabins = new List<string> { request.SelectedClass }
                        }
                    }
                };
                if (request.ReturnDirectFlights)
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
                    searchModifiersAir.ConnectionPreferences = null; 
                }

                var travelportRequest = new CatalogProduct
                {
                    CatalogProductOfferingsQueryRequest = new CatalogProductOfferingsQueryRequest
                    {
                        CatalogProductOfferingsRequest = new CatalogProductOfferingsRequest
                        {
                            Type = "CatalogProductOfferingsRequestAir",
                            MaxNumberOfUpsellsToReturn = 0,
                            OffersPerPage = 100,
                            ContentSourceList = contentSourceList,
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
                                    From = new Location { Value = request.ReturnDeparture },
                                    To = new Location { Value = request.ReturnDestination }
                                },
                                new SearchCriteriaFlight
                                {
                                    Type = "SearchCriteriaFlight",
                                    DepartureDate = request.ReturnDate,
                                    From = new Location { Value = request.ReturnDestination },
                                    To = new Location { Value = request.ReturnDeparture }
                                },
                            },
                            SearchModifiersAir = searchModifiersAir,
                            CustomResponseModifiersAir = new CustomResponseModifiersAir
                            {
                                Type = "CustomResponseModifiersAir",
                                SearchRepresentation = "Journey"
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
                httpRequestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authorizationHeader.Replace("Bearer ", ""));
                //httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJkaXIiLCJlbmMiOiJBMTI4Q0JDLUhTMjU2IiwianRpIjoiYzdiY29ub2xtYWNvIn0..fi2b-1vL2sXcgWS8MZwqpQ.HZCWPplDUCE8lcvC1qxtI8UKTjtUhmyEAz1l57U7Ifw5zu3Psb5HzzSTu1weNz6-vweXXLr-Wf7R0kqhfIt6RJv9fUu1NcW4pmA8p3tHeOk-GvieYOZzV9ztrN-BtrH24YYvvQSRNr7GofWlsZNZMhtufzFULq0CrT3LSz-PfnW3sLgEVFQVN20YU9mJdYVWoUSogHpejDDv14taE4CKVNuNuK0X3PlQIxMs0IDYsSXjIwcVWwTbcdM2B5l9p7q9GO3ZsI28_3VMtYabt2KrcPx87Kfisk12N9f2UC3M-6GOaW1nC5wCvJGMTfbxXnzvN7vDqper1VcUwXzRB3OJY-16mF7VjHeoTxQ1IkzwY3fFEvbHhykXN0Gf9TkBxAUGbq1PxSSq4Z1BdD4hEPIw0ULkvlgBuQyyHlsQaGpGWLi7Oc_DkmPhmr69hB50Ooumak_xQQfYkbIJS8mXr_-keAO3OIGFwqNC_q92KEjelonDXwqB48LXC3eIpc4EbXXtnEKDMqx2TAdQ7IzG6BS9aS6PopnVs4G4ou9XMLShy5hQn8rLrjvj2ZUkhXnfGlOcdmHYvUxzFjdgM2G_bJ1Q2AtXPH5s6uVHkrnoZx2yUxOu9V7muTIkOR6IpAjOhSGeWHR-wyOcuRgXtb-Qq9G8cYy_U09-_4XH10tKy9j6nBmTwDLoROAqwkugqsgLJNyfYNF5GlsT3LUxB6b--eGgi_UFzHY097-uPNRVx3pFhWQNDM-3BVjo-v5AVBunKJHJ1ZRcWRgVEDsAEa3jA5y3Z1Y0jx1sW4d-EXs-lKSVCImG2GrnYyCFZ1GWQAF4HWpujA_ACNGO7vNWHT0ETP2dRv4eTn-Yc_YrHJWlFq0Cz7jXPW0dLNxsKtUsCLbS90hBYZZxJKGdkfhdh2VUWm5sXuI0ZhwYclt1gDoecQ6gHslVoYwFSLOmat7CU_dRoxL-IXSi56VlByqnEW-BlZztd7bKUs_JX50GiaQWCb4TMsHEQLWxdJDLNUVU2j_iEMr9W7fulK6RXYReSqmfSIZ9oHnxOsWETnCMXqAVumde_Fgmv-6ufmzOgZun2t7TQqZ8n7sSi8wVxkEMhQ-qWEpSdm2Q7sHzTcvI6OGKG6vVYMAwHIUfXXQUM1g0IvinExtp8MSaXZNlSJgrub0y19X5mp98ZtJiOFppzyVGHFPIRCAq552KroWfoHVzDly-3igcnTFgCt5asSz-zjSIQN2Au03xbKhQpEZ6SyZquANo_TxwkJZhPo-kroAHhXFGkcJ74F2n4XJDDhULIZshmOydKVkhuL5H8mY0WBp95_rCZwFYIx7E0sOK63eALMWsfCPCd9uAc24P5SRIDllMhwxyhLHxl4Y0-P93o7BAkBt4hFnClVhW-pCYkVVK2qHhpAz_lTv0t7XYX51GUIRd7pA6JPQKJm1WQZKt-_zXCyvCyv-XPWlfuVY2o7J5fM9xKxXVgnjFkygGL6n7c2_yc_jyZ6qmh2sFN3Cifq4EpZawTzwCrqrV_Z3Ti5tTI_cyazr5VWnJg8Huii4sn2IZFiMhNiMa0m0j5F-gDqtNQL-hUeM2lKJ2ELREx6-dpL34lTuxvNY42W6Tc4oYbW6i6O_vjRbdg4C-tJsRpLsUYBHtOwN_vJJliY7u1bBSlBTJgxK_1n9llxR7H2VvEMOjRsjvPE6vYEwdIy0rtGeHDlUCCLisSZ3oa4OHQ-pXPlFtoTaKOpEiLEjwv_WHbiTbrudGs3o-9Rp3tfyjtmAmEo7ojdZrv94pQIDgmqn36QyESuXVHMrNjsN7eq-WSnzgVyU9OvxfA36oP7XMVHBW5AMMHiNaTHEc7lemC1MWDDgQjGtBThNE9Tne7RmrOEv4F5Jg7hKMmk_EKJEs0AUkYmVHg0Vedsfhz89woprVyI3aGDzJQAGKVXZye4sBKQTlQ0rkzho2bC5ER2STu7xXYG4jZzqhRg3yIqaN9BAtMNUU5-S3IwEeIPXNEbdhAX_ACjUKMqDxgyv6HUD1lJQfZSOnp2-iq1XhmZB2Jbf5fLB0wl79XCga915ZbMj3AREHfG18okDjBuObzVmTSpVw3MHNppWfGfMs1x3m2EthAXMcndtoIXzqV-bwoh-jewUHYRT4JhzVE9f4Nt8EbEtvTUMajheIoW_XUlEsckjhi58cPl8itlb7oxkFAzSY0LvmRZdG5AeYqccEausV_2YWFJFwBIqKnNE6uPKtOZQnfj8OZgyc1LxGT_7tuWx5ipbOY0D4sWBcviRXc-TZEZWQ4XGuf210cURgTOsqtF04RnI_zZj-LhOsc84pEBFkpwtF4ldTmOtTpg_esOQIcyXPXYv7OlW5dDLswqoTJEY0XGvP4pKLy6nYToFyRLJa6PlNi8XA1QfSVXVmGsS86Lntao_cb3UNyOW638N_Qale-u6564T4WYzq12Qfc2M4TB4l8uSpT-rnkI_prpnMoDDHVcCmDanRCtV0S3VCrTAlsBtXfBRmhRQ8HvBWw24rc3sGf1Dre5rrNdomY8swvLmrkSh4zLWEuzbCAmu9jELjAFrdLs0q0CJQ-aTuHOxWnT5gfMjHla6-D5cPX1X6Zdf_AB-ArzBAS-M-_YbhWp6oyv_Khzt4iSyhhZAznQd8e1eJRssqKxW00IviHpHFrRsx8_OzxWI.Dca-_exZvU94ZEPIs556Sg");
                httpRequestMessage.Headers.Add("Accept", "application/json");
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "E41F154B-04FC-46AD-9089-011C0C9C4089");
                httpRequestMessage.Headers.Add("taxBreakDown", "true");

                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var searchResults = JsonConvert.DeserializeObject<CatalogProductOfferingsResponseWrapper>(responseBody);

                    if (searchResults != null)
                    {
                        ProcessCatalogProductOfferings(searchResults, contentType);

                        //var processedResponse = new
                        //{
                        //    SequenceOneOfferings = sequenceOneOfferings,
                        //    IdentifierValue
                        //};                        
                        var processedResponse = new
                        {
                            SequenceOneOfferings = sequenceOneOfferings,
                            SequenceTwoOfferings = sequenceTwoOfferings,
                            IdentifierValue
                        };

                        var cacheOptions = new MemoryCacheEntryOptions()
                            .SetSlidingExpiration(TimeSpan.FromMinutes(10))
                            .SetAbsoluteExpiration(TimeSpan.FromHours(1));

                        // Cache the processed response
                        _cache.Set(cacheKey, processedResponse, cacheOptions);

                        return Ok(processedResponse);
                    }
                    return Ok(responseBody);
                }
                else
                {
                    Console.WriteLine("Raw Error Response: " + responseBody);
                    return StatusCode((int)response.StatusCode, $"Error from Travelport: {responseBody}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}
