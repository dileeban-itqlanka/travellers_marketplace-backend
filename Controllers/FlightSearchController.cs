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
        private readonly IConfiguration _config;



        public FlightSearchController(CatalogService catalogService, IHttpClientFactory httpClientFactory, IDistributedCache distributedCache, IMemoryCache cache, DBContext context, IConfiguration config)
        {
            _catalogService = catalogService;
            _httpClientFactory = httpClientFactory;
            _distributedCache = distributedCache;
            _cache = cache;
            _context = context;
            _config = config;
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

                var clientHandler = new HttpClientHandler
                {
                    AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
                };
                var client = new HttpClient(clientHandler);


                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, $"{_config["baseURL"]}/11/air/catalog/search/catalogproductofferings")
                {
                    Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                };
                var credentials = await _context.ApiCredentials.FirstOrDefaultAsync();

                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                httpRequestMessage.Headers.Add("Accept", "application/json");
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", credentials.XauthTravelportAccessgroup);
                httpRequestMessage.Headers.Add("taxBreakDown", "true");
                httpRequestMessage.Headers.Add("Content-Version", "11");

                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var searchResults = JsonConvert.DeserializeObject<CatalogProductOfferingsResponseWrapper>(responseBody);
                    if (searchResults != null)
                    {
                        ProcessCatalogProductOfferings(searchResults, userPreference.ContentType);

                        var processedResponse = new
                        {
                            SequenceOneOfferings = sequenceOneOfferings,
                            SequenceTwoOfferings = sequenceTwoOfferings,
                            IdentifierValue
                        };

                        var cacheOptions = new MemoryCacheEntryOptions()
                            .SetSlidingExpiration(TimeSpan.FromMinutes(10))
                            .SetAbsoluteExpiration(TimeSpan.FromHours(1));

                        _cache.Set(cacheKey, processedResponse, cacheOptions);

                        return Ok(processedResponse);
                    }

                    return Ok(responseBody);
                }
                else
                {
                    return StatusCode((int)response.StatusCode, $"Error from Travelport: {responseBody}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("process-offerings")]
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
                //var client = _httpClientFactory.CreateClient();

                var clientHandler = new HttpClientHandler
                {
                    AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
                };

                var client = new HttpClient(clientHandler);

                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, $"{_config["baseURL"]}/11/air/catalog/search/catalogproductofferings")
                {
                    Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                };

                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                httpRequestMessage.Headers.Add("Accept", "application/json");
                var credentials = await _context.ApiCredentials.FirstOrDefaultAsync();
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", credentials.XauthTravelportAccessgroup);
                httpRequestMessage.Headers.Add("taxBreakDown", "true");
                httpRequestMessage.Headers.Add("Content-Version", "11");

                httpRequestMessage.Headers.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var searchResults = JsonConvert.DeserializeObject<CatalogProductOfferingsResponseWrapper>(responseBody);

                    if (searchResults != null)
                    {
                        ProcessCatalogProductOfferings(searchResults, contentType);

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
