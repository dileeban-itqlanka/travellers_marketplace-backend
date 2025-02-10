using ITQLankaAPI.Models;
using System.Text.Json;
using System.Text;
using System.Linq;
using Azure.Core;

namespace ITQLankaAPI.Services
{
    public class CatalogService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private List<Flight> flightList = new List<Flight>();
        private List<Brand> brandList = new List<Brand>();
        private List<TermsAndConditions> termsList = new List<TermsAndConditions>();
        private List<Product> productList = new List<Product>();

        public CatalogService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        //public CatalogProductOfferingsResponse ProcessCatalogData(CatalogData rawData)
        //{
        //    var processedData = new CatalogProductOfferingsResponse
        //    {
        //        TransactionId = rawData.TransactionId,
        //        Identifier = rawData.CatalogProductOfferings?.Identifier?.Value,
        //        CatalogProductOffering = MapCatalogProductOfferings(rawData.CatalogProductOfferings?.CatalogProductOffering),
        //        ReferenceList = MapReferenceList(rawData.ReferenceList)
        //    };

        //    return processedData;
        //}

        //private List<CatalogProductOffering> MapCatalogProductOfferings(List<CatalogProductOffering> rawOfferings)
        //{
        //    var offerings = new List<CatalogProductOffering>();

        //    foreach (var rawOffering in rawOfferings)
        //    {
        //        var offering = new CatalogProductOffering
        //        {
        //            Sequence = rawOffering.Sequence,
        //            Id = rawOffering.Id,
        //            Departure = rawOffering.Departure,
        //            Arrival = rawOffering.Arrival,
        //            Brand = MapBrands(rawOffering.Brand),
        //            ProductBrandOptions = MapProductBrandOptions(rawOffering.ProductBrandOptions)
        //        };

        //        offerings.Add(offering);
        //    }

        //    return offerings;
        //}

        //private List<Brand> MapBrands(List<Brand> rawBrands)
        //{
        //    var brands = new List<Brand>();

        //    foreach (var rawBrand in rawBrands)
        //    {
        //        var brand = new Brand
        //        {
        //            Name = rawBrand.Name,
        //            BrandRef = rawBrand.BrandRef
        //        };

        //        brands.Add(brand);
        //    }

        //    return brands;
        //}

        //private List<ProductBrandOption> MapProductBrandOptions(List<ProductBrandOption> rawOptions)
        //{
        //    var options = new List<ProductBrandOption>();

        //    foreach (var rawOption in rawOptions)
        //    {
        //        var option = new ProductBrandOption
        //        {
        //            FlightRefs = rawOption.FlightRefs,
        //            ProductBrandOffering = MapProductBrandOfferings(rawOption.ProductBrandOffering)
        //        };

        //        options.Add(option);
        //    }

        //    return options;
        //}

        //private List<ProductBrandOffering> MapProductBrandOfferings(List<ProductBrandOffering> rawOfferings)
        //{
        //    var offerings = new List<ProductBrandOffering>();

        //    foreach (var rawOffering in rawOfferings)
        //    {
        //        var offering = new ProductBrandOffering
        //        {
        //            Price = MapPrice(rawOffering.Price),
        //            Brand = MapBrands(rawOffering.Brand).FirstOrDefault(), // Assuming single brand
        //            Product = MapProducts(rawOffering.Product),
        //            TermsAndConditions = MapTermsAndConditions(rawOffering.TermsAndConditions)
        //        };

        //        offerings.Add(offering);
        //    }

        //    return offerings;
        //}

        //private Price MapPrice(Price rawPrice)
        //{
        //    return new Price
        //    {
        //        CurrencyCode = rawPrice.CurrencyCode,
        //        Base = rawPrice.Base,
        //        TotalTaxes = rawPrice.TotalTaxes,
        //        TotalPrice = rawPrice.TotalPrice
        //    };
        //}

        //private List<Product> MapProducts(List<Product> rawProducts)
        //{
        //    var products = new List<Product>();

        //    foreach (var rawProduct in rawProducts)
        //    {
        //        var product = new Product
        //        {
        //            ProductRef = rawProduct.ProductRef
        //        };

        //        products.Add(product);
        //    }

        //    return products;
        //}

        //private TermsAndConditions MapTermsAndConditions(TermsAndConditions rawTerms)
        //{
        //    return new TermsAndConditions
        //    {
        //        TermsAndConditionsRef = rawTerms.TermsAndConditionsRef
        //    };
        //}

        //private List<ReferenceListItem> MapReferenceList(List<ReferenceListItem> rawReferenceList)
        //{
        //    var referenceItems = new List<ReferenceListItem>();

        //    foreach (var rawItem in rawReferenceList)
        //    {
        //        var referenceItem = new ReferenceListItem
        //        {
        //            Type = rawItem.Type,
        //            Flight = MapFlights(rawItem.Flight)
        //        };

        //        referenceItems.Add(referenceItem);
        //    }

        //    return referenceItems;
        //}

        //private List<Flight> MapFlights(List<Flight> rawFlights)
        //{
        //    var flights = new List<Flight>();

        //    foreach (var rawFlight in rawFlights)
        //    {
        //        var flight = new Flight
        //        {
        //            Id = rawFlight.Id,
        //            Departure = rawFlight.Departure,
        //            Arrival = rawFlight.Arrival
        //        };

        //        flights.Add(flight);
        //    }

        //    return flights;
        //}

        public object TransformPayload(object originalPayload)
        {
            dynamic payload = originalPayload;

            // Transforming the payload
            var transformedPayload = new
            {
                CatalogProductOfferingsQueryRequest = new
                {
                    CatalogProductOfferingsRequest = new
                    {
                        @type = "CatalogProductOfferingsRequestAir",
                        maxNumberOfUpsellsToReturn = 4,
                        contentSourceList = new[] { "GDS" },
                        PassengerCriteria = new[] { new { @type = "PassengerCriteria", number = payload.passengers.adult + payload.passengers.child + payload.passengers.infant, passengerTypeCode = "ADT" } },
                        SearchCriteriaFlight = new[] {
                            new {
                                @type = "SearchCriteriaFlight",
                                departureDate = payload.departureDate,
                                From = new { value = payload.onewaydeparture },
                                To = new { value = payload.onewaydestination }
                            }
                        },
                        SearchModifiersAir = new
                        {
                            @type = "SearchModifiersAir",
                            CarrierPreference = new[] {
                                new
                                {
                                    @type = "CarrierPreference",
                                    preferenceType = "Preferred",
                                    carriers = new[] { "AA" }
                                }
                            }
                        }
                    }
                }
            };

            return transformedPayload;
        }

        public async Task<string> SendCatalogSearchRequestAsync(FlightRequest request)
        {
            var handler = new HttpClientHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
            };

            using var httpClient = new HttpClient(handler);

            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "your_bearer_token_here");
            httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            httpClient.DefaultRequestHeaders.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "your_access_group");
            httpClient.DefaultRequestHeaders.Add("Accept-Version", "11");
            httpClient.DefaultRequestHeaders.Add("Content-Version", "11");

            var payload = TransformPayload(request);
            var jsonContent = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("https://api.pp.travelport.com/11/air/catalog/search/catalogproductofferings", jsonContent);

            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Status Code: {response.StatusCode}");
                Console.WriteLine($"Response Body: {responseBody}");
                throw new HttpRequestException($"Error: {response.StatusCode} - {responseBody}");
            }

            return responseBody;
        }
    }
}
