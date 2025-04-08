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




    public class SmsRequest
    {
        public string To { get; set; }
        public string Message { get; set; }
    }

}
