using Azure;
using Azure.Core;
using ITQLankaAPI.Data;
using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Any;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Text;
using ModelLocation = ITQLankaAPI.Models.Location;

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
                                        Role = traveler.Role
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
                                        PersonName = new PersonName
                                        {
                                            Given = traveler.Given,
                                            Surname = traveler.Surname
                                        }
                                    }
                                }
                        }
                    };

                    var requestContent = JsonConvert.SerializeObject(externalRequest);

                    var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, $"https://api.pp.travelport.net/11/air/book/traveler/reservationworkbench/{workbenchId}/travelers")
                    {
                        Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                    };

                    // Set headers for the API request
                    httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    httpRequestMessage.Headers.Add("Accept", "application/json");
                    httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                    httpRequestMessage.Headers.Add("taxBreakDown", "true");
                    httpRequestMessage.Headers.Add("Content-Version", "11");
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
                //var reservationBody = await MakeReservation(workbenchId, token);

                return Ok(responses);

                //var emailRequest = new EmailRequestModel
                //{
                //    Email = "shafwan.anwer@gmail.com", // Make sure reservationBody contains the correct email
                //    Contact = "+940774452475",
                //    PassengerName = "AMM SHAFWAN",
                //    PNR = "GYR235",
                //    Departure = "CMB",
                //    Arrival = "DXB",
                //    DepartureDate = "2025-04-04",
                //    DepartureTime = "18:50",
                //    Airline = "UL",
                //    Cabin = "Economy"
                //};

                // Call SendEmail and handle the response
                //var emailResult = await SendEmail(emailRequest);
                //var adminemailResult = await SendAdminNotification(emailRequest);

                //// Check if the email sending failed but still proceed with booking
                //if (emailResult is ObjectResult result && result.StatusCode == 500)
                //{
                //    // Log the error instead of returning it
                //    Console.WriteLine($"Email failed: {result.Value}");
                //}

                // **Return all responses (traveler + reservation)**
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpPost("commit")]
        public async Task<IActionResult> Commit([FromHeader(Name = "Authorization")] string authorizationHeader, [FromHeader(Name = "reservationiddevkit")] string workbenchId)
        {

            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
            {
                return BadRequest("Invalid or missing Authorization header.");
            }

            if (string.IsNullOrEmpty(workbenchId))
            {
                return BadRequest("Missing WorkbenchId header.");
            }
            var token = authorizationHeader.Replace("Bearer ", string.Empty);

            var client = _httpClientFactory.CreateClient();

            var requestUrl = $"https://api.pp.travelport.com/11/air/book/reservation/reservations/{workbenchId}";

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, requestUrl);

            // Headers
            httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpRequestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "E41F154B-04FC-46AD-9089-011C0C9C4089");
            httpRequestMessage.Headers.Add("Content-Version", "11"); // ✅ Add this


            // Optional content - Uncomment and modify if required
            httpRequestMessage.Content = new StringContent(string.Empty, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, $"Error making reservation: {responseBody}");
                }

                var result = JsonConvert.DeserializeObject<ReservationRoot>(responseBody);

                var firstOffer = result.ReservationResponse.Reservation.Offer.FirstOrDefault();
                var firstProduct = firstOffer?.Product.FirstOrDefault();
                var firstSegment = firstProduct?.FlightSegment?.FirstOrDefault();
                var amount = firstOffer?.Price.TotalPrice ?? 0;
                var pnr = result.ReservationResponse.Reservation.Receipt?.FirstOrDefault()?.Confirmation?.Locator?.value;
                var passengers = result.ReservationResponse.Reservation.Traveler?.Count ?? 0;
                string tripType = "JourneyBased"; // default

                var displaySequences = result.ReservationResponse.Reservation.ReservationDisplaySequence.DisplaySequence;

                if (displaySequences.Count == 1)
                {
                    tripType = "OneWay";
                }
                else if (displaySequences.Count == 2)
                {
                    var first = displaySequences[0];
                    var second = displaySequences[1];

                    if (first.OfferRef == second.OfferRef && first.ProductRef == second.ProductRef)
                    {
                        tripType = "OneWay";
                    }
                    else
                    {
                        tripType = "Journey";
                    }
                }
                else
                {
                    tripType = "OneWay";
                }

                    var booking = new Booking
                    {
                        TripType = tripType, // or "Return" based on context if known
                        Origin = "N/A",
                        Destination = "N/A",
                        Passengers = passengers,
                        PNR = pnr,
                        Amount = amount,
                        BookingDate = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow
                    };

                try
                {
                    _context.Bookings.Add(booking);
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Failed to save booking: {ex.Message}");
                }

                return Ok(responseBody);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal error: {ex.Message}");
            }
        }



        [HttpPost("send-email")]
        public async Task<IActionResult> SendEmail([FromBody] EmailRequestModel request)
        {
            try
            {
                var smtpClient = new SmtpClient("smtp.office365.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("shafwan.anwer@galileo.lk", "MAR@202425"),
                    EnableSsl = true, // Required for Outlook
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("shafwan.anwer@galileo.lk", "Galileo Flight Booking"),
                    Subject = "Your Flight Booking Confirmation",
                    IsBodyHtml = true, // Enable HTML formatting
                };

                // Dynamically create email body using input
                string emailBody = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; color: #333; }}
                        .container {{ padding: 20px; border: 1px solid #ddd; border-radius: 10px; background-color: #f9f9f9; }}
                        h2 {{ color: #2c3e50; }}
                        .details {{ margin-top: 10px; }}
                        .footer {{ margin-top: 20px; font-size: 12px; color: #777; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <h2>Flight Booking Confirmation</h2>
                        <p>Dear <b>{request.PassengerName}</b>,</p>
                        <p>We are pleased to confirm your flight booking with the details below:</p>

                        <div class='details'>
                            <p><b>Passenger Name:</b> {request.PassengerName}</p>
                            <p><b>Passenger Contact:</b> {request.Contact}</p>
                            <p><b>Booking Reference (PNR):</b> {request.PNR}</p>
                            <p><b>Flight:</b> {request.Departure} ✈ {request.Arrival}</p>
                            <p><b>Departure Date:</b> {request.DepartureDate}</p>
                            <p><b>Departure Time:</b> {request.DepartureTime}</p>
                            <p><b>Airline:</b> {request.Airline}</p>
                            <p><b>Cabin:</b> {request.Cabin}</p>
                        </div>

                        <p>Thank you for choosing Galileo Flights. We wish you a pleasant journey!</p>

                        <div class='footer'>
                            <p><b>Galileo Flight Booking</b><br>
                            📍 123 Travel Street, Colombo, Sri Lanka<br>
                            📧 support@galileo.lk | 📞 +94 77 123 4567</p>
                        </div>
                    </div>
                </body>
                </html>";

                mailMessage.Body = emailBody;
                mailMessage.To.Add(request.Email);

                await smtpClient.SendMailAsync(mailMessage);

                return Ok(new { success = true, message = "Flight booking email sent successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Failed to send email.", error = ex.Message });
            }
        }

        [HttpPost("send-admin-notification")]
        public async Task<IActionResult> SendAdminNotification([FromBody] EmailRequestModel request)
        {
            try
            {
                var smtpClient = new SmtpClient("smtp.office365.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("shafwan.anwer@galileo.lk", "MAR@202425"),
                    EnableSsl = true, // Required for Outlook
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("shafwan.anwer@galileo.lk", "Galileo Flight Booking"),
                    Subject = "New Flight Booking Notification",
                    IsBodyHtml = true, // Enable HTML formatting
                };

                // Dynamically create email body for the admin notification
                string emailBody = $@"
        <html>
        <head>
            <style>
                body {{ font-family: Arial, sans-serif; color: #333; }}
                .container {{ padding: 20px; border: 1px solid #ddd; border-radius: 10px; background-color: #f9f9f9; }}
                h2 {{ color: #2c3e50; }}
                .details {{ margin-top: 10px; }}
                .footer {{ margin-top: 20px; font-size: 12px; color: #777; }}
            </style>
        </head>
        <body>
            <div class='container'>
                <h2>New Flight Booking Notification</h2>
                <p>A new flight booking has been confirmed with the following details:</p>

                <div class='details'>
                    <p><b>Passenger Name:</b> {request.PassengerName}</p>
                    <p><b>Passenger Contact:</b> {request.Contact}</p>
                    <p><b>Booking Reference (PNR):</b> {request.PNR}</p>
                    <p><b>Flight:</b> {request.Departure} ✈ {request.Arrival}</p>
                    <p><b>Departure Date:</b> {request.DepartureDate}</p>
                    <p><b>Departure Time:</b> {request.DepartureTime}</p>
                    <p><b>Airline:</b> {request.Airline}</p>
                    <p><b>Cabin:</b> {request.Cabin}</p>
                    <p><b>Passenger Email:</b> {request.Email}</p>
                </div>

                <p>Please review the booking and take the necessary actions.</p>

                <div class='footer'>
                    <p><b>Galileo Flight Booking</b><br>
                    📍 123 Travel Street, Colombo, Sri Lanka<br>
                    📧 support@galileo.lk | 📞 +94 77 123 4567</p>
                </div>
            </div>
        </body>
        </html>";

                mailMessage.Body = emailBody;
                mailMessage.To.Add("admin@galileo.lk"); // Admin's email address

                await smtpClient.SendMailAsync(mailMessage);

                return Ok(new { success = true, message = "Admin notification email sent successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Failed to send admin notification email.", error = ex.Message });
            }
        }


    }

    public class EmailRequestModel
    {
        public string Email { get; set; }
        public string Contact { get; set; }
        public string PassengerName { get; set; }
        public string PNR { get; set; }
        public string Departure { get; set; }
        public string Arrival { get; set; }
        public string DepartureDate { get; set; }
        public string DepartureTime { get; set; }
        public string Airline { get; set; }
        public string Cabin { get; set; }
    }
}
