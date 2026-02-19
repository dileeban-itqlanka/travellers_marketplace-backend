using ITQLankaAPI.Data;
using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ITQLankaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IssueTicketController : ControllerBase
    {

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly DBContext _context;

        public IssueTicketController(IHttpClientFactory httpClientFactory, DBContext context)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
        }

        [HttpPost("start-session")]
        public async Task<IActionResult> StartSession([FromHeader(Name = "Authorization")] string authorizationHeader, [FromHeader(Name = "pnrdevkit")] string PNRDevKit)
        {

            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
            {
                return BadRequest("Invalid or missing Authorization header.");
            }

            if (string.IsNullOrEmpty(PNRDevKit))
            {
                return BadRequest("Missing PNRDevKit header.");
            }

            var token = authorizationHeader.Replace("Bearer ", string.Empty);

            var client = _httpClientFactory.CreateClient();

            var requestUrl = $"https://api.pp.travelport.com/11/air/book/session/reservationworkbench/buildfromlocator?Locator={PNRDevKit}";

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, requestUrl);

            httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpRequestMessage.Headers.Add("Accept", "application/json");
            httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
            httpRequestMessage.Headers.Add("taxBreakDown", "true");
            httpRequestMessage.Headers.Add("Content-Version", "11");

            try
            {

                var response = await client.SendAsync(httpRequestMessage);
                var responseBody = await response.Content.ReadAsStringAsync();                    

                if (!response.IsSuccessStatusCode)
                {
                     return StatusCode((int)response.StatusCode, $"Error making reservation: {responseBody}");
                }
                // Parse and extract the Identifier value
                using var doc = JsonDocument.Parse(responseBody);
                var identifierValue = doc.RootElement
                    .GetProperty("ReservationResponse")
                    .GetProperty("Identifier")
                    .GetProperty("value")
                    .GetString();

                // Call FOP API with token and identifier
                var (fopSuccess, fopResponse, fopError) = await CallFopApi(token, identifierValue);
                if (!fopSuccess)
                    return StatusCode(500, $"FOP call failed: {fopError}");

                return Ok(new
                {
                    Commit = JsonDocument.Parse(responseBody).RootElement,
                    FOP = JsonDocument.Parse(fopResponse).RootElement
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal error: {ex.Message}");
            }
        }


        private async Task<(bool Success, string Response, string ErrorMessage)> CallFopApi(string token, string identifier)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                var requestUrl = $"https://api.pp.travelport.com/11/air/payment/reservationworkbench/{identifier}/formofpayment";

                var fopPayload = new
                {
                    FormOfPaymentCash = new
                    {
                        id = "formOfPayment_1",
                        FormOfPaymentRef = "formOfPayment_1",
                        Identifier = new
                        {
                            authority = "Travelport",
                            value = "A0656EFF-FAF4-456F-B061-0161008D6FOP"
                        }
                    }
                };

                var json = JsonSerializer.Serialize(fopPayload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                request.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "E41F154B-04FC-46AD-9089-011C0C9C4089");
                request.Headers.Add("Content-Version", "11");
                request.Content = content;

                var response = await client.SendAsync(request);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return (false, null, responseBody);

                return (true, responseBody, null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }


        [HttpPost("make-payment")]
        public async Task<IActionResult> MakePayment([FromHeader(Name = "Authorization")] string authorizationHeader,[FromBody] PaymentRequestModel paymentRequest)
        {
            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
            {
                return BadRequest("Invalid or missing Authorization header.");
            }

            var token = authorizationHeader.Replace("Bearer ", string.Empty);
            var client = _httpClientFactory.CreateClient();

            var requestUrl = $"https://api.pp.travelport.com/11/air/paymentoffer/reservationworkbench/{paymentRequest.Identifier}/payments";

            var payload = new
            {
                Payment = new
                {
                    id = "payment_1",
                    Identifier = new
                    {
                        authority = paymentRequest.Authority,
                        value = paymentRequest.PaymentIdentifier
                    },
                    Amount = new
                    {
                        code = paymentRequest.Code,
                        minorUnit = 2,
                        currencySource = "Charged",
                        approximateInd = true,
                        value = paymentRequest.Amount
                    },
                    FormOfPaymentIdentifier = new
                    {
                        id = "formOfPayment_1",
                        FormOfPaymentRef = "formOfPayment_1",
                        Identifier = new
                        {
                            authority = paymentRequest.Authority,
                            value = paymentRequest.Identifier
                        }
                    },
                    OfferIdentifier = new[]
                    {
                new
                {
                    id = paymentRequest.OfferIdentifier,
                    offerRef = paymentRequest.OfferIdentifier,
                    Identifier = new
                    {
                        authority = paymentRequest.Authority,
                        value = paymentRequest.FormOfPaymentIdentifier
                    }
                }
            }
                }
            };

            var json = JsonSerializer.Serialize(payload);
            var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            request.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "E41F154B-04FC-46AD-9089-011C0C9C4089");
            request.Headers.Add("Content-Version", "11");
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.SendAsync(request);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, responseBody);
                }

                // 🔽 Add this block
                var (reservationSuccess, reservationResponse, reservationError) = await CallReservationApi(token, paymentRequest.Identifier);
                if (!reservationSuccess)
                    return StatusCode(500, $"Reservation call failed: {reservationError}");

                return Ok(new
                {
                    Identifier = paymentRequest.Identifier,
                    Reservation = JsonDocument.Parse(reservationResponse).RootElement
                });

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal error: {ex.Message}");
            }
        }

        private async Task<(bool Success, string Response, string ErrorMessage)> CallReservationApi(string token, string identifier)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                var requestUrl = $"https://api.pp.travelport.com/11/air/book/reservation/reservations/{identifier}";

                var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                request.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "E41F154B-04FC-46AD-9089-011C0C9C4089");
                request.Headers.Add("Content-Version", "11");

                request.Content = new StringContent(string.Empty, Encoding.UTF8, "application/json");

                var response = await client.SendAsync(request);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return (false, null, responseBody);

                return (true, responseBody, null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }

        //[HttpPost("payhere/generate-hash")]
        //public IActionResult GenerateHash([FromBody] PayHereRequestModel model)
        //{
        //    var merchantId = "1230346";
        //    var merchantSecret = "YourMerchantSecret";
        //    var orderId = model.OrderId;
        //    var amount = model.Amount.ToString("F2", CultureInfo.InvariantCulture); // "1000.00"
        //    var currency = model.Currency;

        //    var localMd5 = CreateMD5(merchantSecret).ToUpperInvariant();
        //    var hashSource = merchantId + orderId + amount + currency + localMd5;
        //    var hash = CreateMD5(hashSource).ToUpperInvariant();

        //    return Ok(new { hash });
        //}

        private string CreateMD5(string input)
        {
            using (var md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }


        [HttpPost("payhere/notify")]
        public IActionResult Notify()
        {
            var form = Request.Form;

            string merchantId = form["merchant_id"];
            string orderId = form["order_id"];
            string payhereAmount = form["payhere_amount"];
            string payhereCurrency = form["payhere_currency"];
            string statusCode = form["status_code"];
            string md5sig = form["md5sig"];

            var merchantSecret = "YourMerchantSecret";
            var localMd5 = CreateMD5(merchantSecret).ToUpperInvariant();

            var generatedSig = CreateMD5(
                merchantId + orderId + payhereAmount + payhereCurrency + statusCode + localMd5
            ).ToUpperInvariant();

            if (generatedSig == md5sig && statusCode == "2")
            {
                // ✅ Payment is verified & successful
                // TODO: Update DB as success
            }
            else
            {
                // ❌ Invalid or failed
                // TODO: Mark as failed or log attempt
            }

            return Ok();
        }



    }
}
