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
