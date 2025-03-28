using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace ITQLankaAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        [HttpGet("send-email")]
        public async Task<IActionResult> SendEmail()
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

                // HTML Email Body (Properly formatted)
                string emailBody = @"
                <html>
                <head>
                    <style>
                        body { font-family: Arial, sans-serif; color: #333; }
                        .container { padding: 20px; border: 1px solid #ddd; border-radius: 10px; background-color: #f9f9f9; }
                        h2 { color: #2c3e50; }
                        .details { margin-top: 10px; }
                        .footer { margin-top: 20px; font-size: 12px; color: #777; }
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <h2>Flight Booking Confirmation</h2>
                        <p>Dear <b>John Doe</b>,</p>
                        <p>We are pleased to confirm your flight booking with the details below:</p>

                        <div class='details'>
                            <p><b>Passenger Name:</b> John Doe</p>
                            <p><b>Booking Reference (PNR):</b> ABC12345</p>
                            <p><b>Flight:</b> Colombo (CMB) ✈ Dubai (DXB)</p>
                            <p><b>Departure Date:</b> 10th April 2025</p>
                            <p><b>Departure Time:</b> 10:30 AM</p>
                            <p><b>Airline:</b> Emirates (EK202)</p>
                            <p><b>Cabin:</b> Economy</p>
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
                mailMessage.To.Add("shafwan.anwer@gmail.com");

                await smtpClient.SendMailAsync(mailMessage);

                return Ok(new { success = true, message = "Flight booking email sent successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Failed to send email.", error = ex.Message });
            }
        }



        [HttpPost("send-sms")]
        public IActionResult SendSms([FromBody] SmsRequest smsRequest)
        {
            try
            {
                const string accountSid = "your-twilio-account-sid";
                const string authToken = "your-twilio-auth-token";

                //TwilioClient.Init(accountSid, authToken);

                //var message = MessageResource.Create(
                //    body: smsRequest.Message,
                //    from: new Twilio.Types.PhoneNumber("your-twilio-phone-number"),
                //    to: new Twilio.Types.PhoneNumber(smsRequest.To)
                //);

                //return Ok(new { success = true, message = "SMS sent successfully.", sid = message.Sid });
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Failed to send SMS.", error = ex.Message });
            }
        }
    }

    public class EmailRequest
    {
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }

    public class SmsRequest
    {
        public string To { get; set; }
        public string Message { get; set; }
    }

}
