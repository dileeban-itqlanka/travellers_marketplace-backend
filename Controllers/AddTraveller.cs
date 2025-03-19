using ITQLankaAPI.Data;
using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace ITQLankaAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AddTraveller : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly DBContext _context;

        public AddTraveller(IHttpClientFactory httpClientFactory, DBContext context)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
        }

        [HttpPost("add-traveler")]
        public async Task<IActionResult> Traveler([FromBody] TravelerRequest request,[FromHeader(Name = "Authorization")] string authorizationHeader,[FromHeader(Name = "WorkbenchId")] string workbenchId)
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

                foreach (var traveler in request.Travelers)
                {

                    var externalRequest = new
                    {
                        Traveler = new ExternalTraveler
                        {
                            Gender = traveler.Gender, // Ensure correct format ("M"/"F" if required)
                            BirthDate = traveler.BirthDate.ToString("yyyy-MM-dd"),
                            //Id = "trav_1",
                            PassengerTypeCode = traveler.PassengerTypeCode,
                            PersonName = new PersonNameDetail
                            {
                                Given = traveler.Given,
                                Surname = traveler.Surname
                            },
                            Telephone = new List<TelephoneDetail>
                                {
                                    new TelephoneDetail
                                    {
                                        CountryAccessCode = traveler.CountryAccessCode,
                                        PhoneNumber = traveler.PhoneNumber,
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
                                        IssueCountry = traveler.IssueCountry,
                                        BirthDate = traveler.BirthDate.ToString("yyyy-MM-dd"),
                                        Gender = traveler.Gender,
                                        PersonName = new PersonNameDetail
                                        {
                                            Given = traveler.Given,
                                            Surname = traveler.Surname
                                        }
                                    }
                                }
                        }
                    };

                    var requestContent = JsonConvert.SerializeObject(externalRequest);

                    var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, $"https://api.pp.travelport.com/11/air/book/traveler/reservationworkbench/{workbenchId}/travelers")
                    {
                        Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                    };

                    // Set headers for the API request
                    httpRequestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                    httpRequestMessage.Headers.Add("Accept", "application/json");
                    httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                    httpRequestMessage.Headers.Add("taxBreakDown", "true");

                    //function to add to aray 
                    // end

                    var response = await client.SendAsync(httpRequestMessage);
                    var responseBody = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        responses.Add(responseBody);

                        try
                        {
                            var customer = new Customer
                            {
                                CustomerName = traveler.Given +" "+ traveler.Surname,
                                Contact = traveler.CountryAccessCode + traveler.PhoneNumber,
                                BookingDate = DateTime.UtcNow,
                                Email = traveler.Email
                            };

                            _context.Customers.Add(customer);
                            await _context.SaveChangesAsync();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error adding customer: {ex.Message}");
                        }
                    }
                    else
                    {
                        // Log error or return response immediately if one of the requests fails
                        Console.WriteLine("Raw Error Response: " + responseBody);
                        return StatusCode((int)response.StatusCode, $"Error from Travelport API: {responseBody}");
                    }

                }

                // **STEP 2: Fetch the reservation after adding traveler(s)**
                var reservationUrl = $"https://api.pp.travelport.com/11/air/book/reservation/reservations/{workbenchId}";
                var reservationRequest = new HttpRequestMessage(HttpMethod.Get, reservationUrl);
                reservationRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                reservationRequest.Headers.Add("Accept", "application/json");
                reservationRequest.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                reservationRequest.Headers.Add("taxBreakDown", "true");

                var reservationResponse = await client.SendAsync(reservationRequest);
                var reservationBody = await reservationResponse.Content.ReadAsStringAsync();

                if (!reservationResponse.IsSuccessStatusCode)
                {
                    return StatusCode((int)reservationResponse.StatusCode, $"Error fetching reservation: {reservationBody}");
                }

                // **Return all responses (traveler + reservation)**
                return Ok(new { Travelers = responses, Reservation = reservationBody });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}
