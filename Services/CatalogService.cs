using ITQLankaAPI.Models;
using System.Text.Json;
using System.Text;
using Azure.Core;

namespace ITQLankaAPI.Services
{
    public class CatalogService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CatalogService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<string> SendCatalogSearchRequestAsync(OneWayFlightRequest request, string authorizationHeader)
        {
            var handler = new HttpClientHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
            };

            var httpClient = new HttpClient(handler);

            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authorizationHeader.Replace("Bearer ", ""));
            httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            httpClient.DefaultRequestHeaders.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "{{XAUTH_TRAVELPORT_ACCESSGROUP_1G}}");
            httpClient.DefaultRequestHeaders.Add("Accept-Version", "11");
            httpClient.DefaultRequestHeaders.Add("Content-Version", "11");

            var requestBody = new
            {
                CatalogProductOfferingsQueryRequest = new
                {
                    CatalogProductOfferingsRequest = new
                    {
                        @type = "CatalogProductOfferingsRequestAir",
                        maxNumberOfUpsellsToReturn = 4,
                        contentSourceList = new[] { "GDS" },
                        PassengerCriteria = new[]
              {
                new
                {
                    @type = "PassengerCriteria",
                    number = request.Passengers.Adult + request.Passengers.Child + request.Passengers.Infant,
                    passengerTypeCode = "ADT"
                }
                        },
                        SearchCriteriaFlight = new[]
                        {
                            new
                            {
                    @type = "SearchCriteriaFlight",
                                departureDate = request.DepartureDate,
                    From = new { value = request.OnewayDeparture },
                    To = new { value = request.OnewayDestination }
                }
            }
                    }
                }
            };


            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8);
            jsonContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            var response = await httpClient.PostAsync("https://api.pp.travelport.com/11/air/catalog/search/catalogproductofferings", jsonContent);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Status Code: {response.StatusCode}");
                Console.WriteLine($"Response Body: {responseBody}");
                throw new HttpRequestException($"Error: {response.StatusCode} - {responseBody}");
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Error: {response.StatusCode} - {error}");
            }
            return responseBody;
        }
    }
}
