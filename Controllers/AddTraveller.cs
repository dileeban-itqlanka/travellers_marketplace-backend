using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ITQLankaAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AddTraveller : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AddTraveller(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("add-traveler")]
        public async Task<IActionResult> Traveler([FromBody] List<Traveller> request, [FromHeader(Name = "Authorization")] string authorizationHeader, [FromHeader(Name = "WorkbenchId")] string workbenchId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
            {
                return BadRequest("Invalid or missing Authorization header.");
            }

            if (string.IsNullOrEmpty(workbenchId))
            {
                return BadRequest("Missing WorkbenchId header.");
            }


            var token = authorizationHeader.Replace("Bearer ", string.Empty);

            try
            {
                var client = _httpClientFactory.CreateClient();
                var responses = new List<string>();

                // Loop through the array of travelers
                foreach (var traveler in request)
                {

                    var externalTraveler = new ExternalTraveler
                    {
                        Gender = traveler.Gender,
                        BirthDate = traveler.BirthDate.ToString("yyyy-MM-dd"),
                        Id = "trav_1", // Example ID, can be dynamically generated
                        PassengerTypeCode = "ADT", // Example passenger type code
                        PersonName = new PersonNameDetail
                        {
                            Given = traveler.Given,
                            Surname = traveler.Surname
                        },
                        Telephone = new List<TelephoneDetail>
                {
                    new TelephoneDetail
                    {
                        CountryAccessCode = "1", // Example country code
                        PhoneNumber = traveler.PhoneNumber,
                        Id = "4"
                    }
                },
                        Email = new List<EmailDetail>
                {
                    new EmailDetail
                    {
                        Value = traveler.Email
                    }
                },
                        TravelDocument = new List<TravelDocumentDetail>
                {
                    new TravelDocumentDetail
                    {
                        DocNumber = traveler.DocNumber,
                        DocType = traveler.DocType,
                        ExpireDate = traveler.ExpireDate.ToString("yyyy-MM-dd"),
                        IssueCountry = "US", // Example issue country
                        BirthDate = traveler.BirthDate.ToString("yyyy-MM-dd"),
                        Gender = traveler.Gender,
                        PersonName = new PersonNameDetail
                        {
                            Given = traveler.Given,
                            Surname = traveler.Surname
                        }
                    }
                }
                    };

                    var requestContent = JsonConvert.SerializeObject(externalTraveler);

                    var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://api.pp.travelport.com/11/air/book/traveler/reservationworkbench/{{reservationIdDevKit}}/travelers")
                    {
                        Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                    };

                    // Set headers for the API request
                    httpRequestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                    httpRequestMessage.Headers.Add("Accept", "application/json");
                    httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                    httpRequestMessage.Headers.Add("taxBreakDown", "true");

                    var response = await client.SendAsync(httpRequestMessage);
                    var responseBody = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        responses.Add(responseBody);
                    }
                    else
                    {
                        // Log error or return response immediately if one of the requests fails
                        Console.WriteLine("Raw Error Response: " + responseBody);
                        return StatusCode((int)response.StatusCode, $"Error from Travelport API: {responseBody}");
                    }
                }

                // Return a response containing all the successful responses from the external API calls
                return Ok(responses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}
