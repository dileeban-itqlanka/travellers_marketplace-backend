using Azure;
using Azure.Core;
using ITQLankaAPI.Services;
using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using Microsoft.OpenApi.Any;
using ITQLankaAPI.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Net;
using System.Net.Mail;
using ModelLocation = ITQLankaAPI.Models.Location;

namespace ITQLankaAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AddTraveller : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly DBContext _context;
        private readonly IConfiguration _config;

        public AddTraveller(IHttpClientFactory httpClientFactory, DBContext context, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
            _config = config;
        }

        [HttpPost("add-traveler")]
        public async Task<IActionResult> Traveler([FromBody] TravelerRequest request, [FromHeader(Name = "Authorization")] string authorizationHeader, [FromHeader(Name = "reservationIdDevKit")] string workbenchId)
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
                            PassengerTypeCode = traveler.PassengerTypeCode,
                            PersonName = new PersonNameDetail
                            {   
                                Prefix = traveler.Prefix,
                                Given = traveler.Given,
                                Surname = traveler.Surname
                            },
                            Telephone = new List<TelephoneDetail>
                            {
                                new TelephoneDetail
                                {
                                    CountryAccessCode =_config["AgencyDetails:CountryAccessCode"],
                                    PhoneNumber = $"{_config["AgencyDetails:PhoneNumber"]} " +
                                                  $"{_config["AgencyDetails:AgencyName"]} " +
                                                  $"{_config["AgencyDetails:ContactPerson"]}",
                                    Role = _config["AgencyDetails:Role"]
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
                                        Prefix = traveler.Prefix,
                                        Given = traveler.Given,
                                        Surname = traveler.Surname
                                    }
                                }
                            }
                        }
                    };

                    var requestContent = JsonConvert.SerializeObject(externalRequest);

                    var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, $"{_config["baseURL"]}/11/air/book/traveler/reservationworkbench/{workbenchId}/travelers")
                    {
                        Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                    };
                    var credentials = await _context.ApiCredentials.FirstOrDefaultAsync();

                    // Set headers for the API request
                    httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    httpRequestMessage.Headers.Add("Accept", "application/json");
                    httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", credentials.XauthTravelportAccessgroup);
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
                                CustomerName = traveler.Given + " " + traveler.Surname,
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
                return Ok(responses);
                //**Return all responses(traveler +reservation)**
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpPost("commit")]
        public async Task<IActionResult> Commit([FromHeader(Name = "Authorization")] string authorizationHeader, [FromHeader(Name = "reservationIdDevKit")] string workbenchId)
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

            var requestUrl = $"{_config["baseURL"]}/11/air/book/reservation/reservations/{workbenchId}";

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, requestUrl);

            // Headers
            httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpRequestMessage.Headers.Add("Accept", "application/json");
            var credentials = await _context.ApiCredentials.FirstOrDefaultAsync();
            httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", credentials.XauthTravelportAccessgroup);
            httpRequestMessage.Headers.Add("taxBreakDown", "true");
            httpRequestMessage.Headers.Add("Content-Version", "11");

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
                if (result?.ReservationResponse?.Reservation == null)
                {
                    return BadRequest(new { error = "Reservation failed", details = responseBody });
                }
                var firstOffer = result.ReservationResponse.Reservation.Offer.FirstOrDefault();
                var firstProduct = firstOffer?.Product.FirstOrDefault();
                var firstSegment = firstProduct?.FlightSegment?.FirstOrDefault();
                var amount = firstOffer?.Price.TotalPrice ?? 0;
                var pnr = result.ReservationResponse.Reservation.Receipt[0].Confirmation?.Locator?.value;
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
                    TripType = tripType, 
                    Origin = firstSegment?.Flight?.Departure?.Location,
                    Destination = firstSegment?.Flight?.Arrival?.Location,
                    Passengers = passengers,
                    PNR = pnr,
                    Amount = amount,
                    BookingDate = firstSegment?.Flight?.Departure?.Date,
                    BookingTime = firstSegment?.Flight?.Departure?.Time,
                    CreatedAt = DateTime.Now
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

                var user = await _context.Customers.FirstOrDefaultAsync();

                var bookingRes = await _context.Bookings.FirstOrDefaultAsync();

                var passangerFlight = firstProduct?.PassengerFlight?.FirstOrDefault();
                var flightProduct = passangerFlight?.FlightProduct?.FirstOrDefault();

                var emailRequest = new EmailRequestModel
                {
                    Email = user.Email,
                    Contact = user.Contact,
                    PassengerName = user.CustomerName,
                    PNR = bookingRes.PNR,
                    Departure = bookingRes.Origin,
                    Arrival = bookingRes.Destination,
                    DepartureDate = bookingRes.BookingDate,
                    DepartureTime = bookingRes.BookingTime,
                    Airline = firstSegment?.Flight?.Carrier,
                    Cabin = flightProduct.Cabin,
                };

                var SmsRequest = new SmsRequest
                {
                    To = user.Contact,
                    Message = "<html>\r\n<body style='font-family:Arial; color:#333'>\r\n<div style='padding:20px; border:1px solid #ddd; border-radius:10px; background:#f9f9f9'>\r\n<h2 style='color:#2c3e50'>Flight Booking Confirmation</h2>\r\n<p>Dear <b>{request.PassengerName}</b>,</p>\r\n<p>Your flight booking has been successfully confirmed.</p>\r\n\r\n<hr/>\r\n\r\n<p><b>Passenger Name:</b> {request.PassengerName}</p>\r\n<p><b>Contact:</b> {request.Contact}</p>\r\n<p><b>PNR:</b> {request.PNR}</p>\r\n<p><b>Flight:</b> {request.Departure} ✈ {request.Arrival}</p>\r\n<p><b>Departure Date:</b> {request.DepartureDate}</p>\r\n<p><b>Departure Time:</b> {request.DepartureTime}</p>\r\n<p><b>Airline:</b> {request.Airline}</p>\r\n<p><b>Cabin:</b> {request.Cabin}</p>\r\n\r\n<br/>\r\n<p>Thank you for choosing Galileo Flights. We wish you a pleasant journey!</p>\r\n\r\n<hr/>\r\n<p style='font-size:12px; color:#777'>\r\n<b>Galileo Flight Booking</b><br/>\r\nColombo, Sri Lanka<br/>\r\n support@galileo.lk , +94 77 123 4567\r\n</p>\r\n</div>\r\n</body>\r\n</html>",
                };

                //Call SendEmail and handle the response
                // var emailResult = await SendEmail(emailRequest);
                //var adminemailResult = await SendAdminNotification(emailRequest);

                // Check if the email sending failed but still proceed with booking
                //if (emailResult is ObjectResult results && results.StatusCode == 500)
                //{
                //    // Log the error instead of returning it
                //    Console.WriteLine($"Email failed: {results.Value}");
                //}

                //Call sendSMS function
                //var smsResult = SendSms(SmsRequest);
                return Ok(responseBody);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal error: {ex.Message}");
            }
        }



        
        private async Task<IActionResult> SendEmail([FromBody] EmailRequestModel request)
        {
            try
            {
                var smtpClient = new SmtpClient(_config["EmailSettings:SmtpServer"])
                {
                    Port = int.Parse(_config["EmailSettings:Port"]),
                    Credentials = new NetworkCredential(
                        _config["EmailSettings:SenderEmail"],
                        _config["EmailSettings:AppPassword"]
                    ),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(
                        _config["EmailSettings:SenderEmail"],
                        "Galileo Flight Booking"
                    ),
                    Subject = "Your Flight Booking Confirmation",
                    IsBodyHtml = true,
                };

                string emailBody = $@"
                <html>
                <body style='font-family:Arial; color:#333'>
                    <div style='padding:20px; border:1px solid #ddd; border-radius:10px; background:#f9f9f9'>
                        <h2 style='color:#2c3e50'>Flight Booking Confirmation</h2>
                        <p>Dear <b>{request.PassengerName}</b>,</p>
                        <p>Your flight booking has been successfully confirmed.</p>

                        <hr/>

                        <p><b>Passenger Name:</b> {request.PassengerName}</p>
                        <p><b>Contact:</b> {request.Contact}</p>
                        <p><b>PNR:</b> {request.PNR}</p>
                        <p><b>Flight:</b> {request.Departure} ✈ {request.Arrival}</p>
                        <p><b>Departure Date:</b> {request.DepartureDate}</p>
                        <p><b>Departure Time:</b> {request.DepartureTime}</p>
                        <p><b>Airline:</b> {request.Airline}</p>
                        <p><b>Cabin:</b> {request.Cabin}</p>

                        <br/>
                        <p>Thank you for choosing Galileo Flights. We wish you a pleasant journey!</p>

                        <hr/>
                        <p style='font-size:12px; color:#777'>
                            <b>Galileo Flight Booking</b><br/>
                            Colombo, Sri Lanka<br/>
                            support@galileo.lk | +94 77 123 4567
                        </p>
                    </div>
                </body>
                </html>";

                mailMessage.Body = emailBody;
                mailMessage.To.Add(request.Email);

                await smtpClient.SendMailAsync(mailMessage);

                return Ok(new
                {
                    success = true,
                    message = "Flight booking email sent successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to send email.",
                    error = ex.Message
                });
            }
        }

        
        private async Task<IActionResult> SendAdminNotification([FromBody] EmailRequestModel request)
        {
            try
            {
                var smtpClient = new SmtpClient(_config["EmailSettings:SmtpServer"])
                {
                    Port = int.Parse(_config["EmailSettings:Port"]),
                    Credentials = new NetworkCredential(
                        _config["EmailSettings:SenderEmail"],
                        _config["EmailSettings:AppPassword"]
                    ),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(
                        _config["EmailSettings:SenderEmail"],
                        "Galileo Flight Booking"
                    ),
                    Subject = "New Flight Booking Confirmation",
                    IsBodyHtml = true,
                };

                string emailBody = $@"
                <html>
                <body style='font-family:Arial'>
                    <h2>New Flight Booking Notification</h2>
                    <p><b>Passenger Name:</b> {request.PassengerName}</p>
                    <p><b>Contact:</b> {request.Contact}</p>
                    <p><b>PNR:</b> {request.PNR}</p>
                    <p><b>Flight:</b> {request.Departure} ✈ {request.Arrival}</p>
                    <p><b>Date:</b> {request.DepartureDate}</p>
                    <p><b>Time:</b> {request.DepartureTime}</p>
                    <p><b>Airline:</b> {request.Airline}</p>
                    <p><b>Cabin:</b> {request.Cabin}</p>
                    <p><b>Email:</b> {request.Email}</p>
                </body>
                </html>";

                mailMessage.Body = emailBody;
                mailMessage.To.Add("dileebandileeban6@gmail.com");

                await smtpClient.SendMailAsync(mailMessage);

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        private IActionResult SendSms([FromBody] SmsRequest smsRequest)
        {
            try
            {
                //string accountSid = _config["Twilio:AccountSid"];
                //string authToken = _config["Twilio:AuthToken"];
                //string fromNumber = _config["Twilio:FromNumber"];

                //TwilioClient.Init(accountSid, authToken);

                // 3. Send the message
                //var message = MessageResource.Create(
                    //body: smsRequest.Message,
                    //from: new Twilio.Types.PhoneNumber(fromNumber),
                    //to: new Twilio.Types.PhoneNumber(smsRequest.To)
                //);

                //return Ok(new { success = true, message = "SMS sent successfully.", sid = message.Sid });
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Failed to send SMS.", error = ex.Message });
            }
        }

        public class SmsRequest
        {
            public string To { get; set; }
            public string Message { get; set; }
        }
        public class EmailRequestModel
        {
            public string Email { get; set; }
            public string Contact { get; set; }
            public string PassengerName { get; set; }
            public string PNR { get; set; }
            public string Departure { get; set; }
            public string Arrival { get; set; }
            public DateTime? DepartureDate { get; set; }
            public string DepartureTime { get; set; }
            public string Airline { get; set; }
            public string Cabin { get; set; }
        }

    }
}
