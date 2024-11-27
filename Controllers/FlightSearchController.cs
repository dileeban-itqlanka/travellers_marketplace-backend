using ITQLankaAPI.Models;
using ITQLankaAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Globalization;


namespace ITQLankaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlightSearchController : Controller
    {

        private readonly CatalogService _catalogService;
        private readonly IHttpClientFactory _httpClientFactory;


        public FlightSearchController(CatalogService catalogService, IHttpClientFactory httpClientFactory)
        {
            _catalogService = catalogService;
            _httpClientFactory = httpClientFactory;

        }

        [HttpPost("one-way")]
        public async Task<IActionResult> BookOneWayFlight([FromBody] OneWayFlightRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var formattedDepartureDate = "2024-11-29";

                // Step 1: Map the frontend request to Travelport format
                var travelportRequest = new CatalogProduct
                {
                    CatalogProductOfferingsQueryRequest = new CatalogProductOfferingsQueryRequest
                    {
                        CatalogProductOfferingsRequest = new CatalogProductOfferingsRequest
                        {
                            Type = "CatalogProductOfferingsRequestAir",
                            MaxNumberOfUpsellsToReturn = 4,
                            ContentSourceList = new List<string> { "GDS" },
                            PassengerCriteria = new List<PassengerCriteria>
                {
                    new PassengerCriteria
                    {
                        Type = "PassengerCriteria",
                        Number = request.Passengers.Adult,
                        PassengerTypeCode = "ADT"
                    },
                    new PassengerCriteria
                    {
                        Type = "PassengerCriteria",
                        Number = request.Passengers.Child,
                        PassengerTypeCode = "CHD"
                    }
                },
                            SearchCriteriaFlight = new List<SearchCriteriaFlight>
                {
                    new SearchCriteriaFlight
                    {
                        Type = "SearchCriteriaFlight",
                        DepartureDate = formattedDepartureDate,
                        From = new Location { Value = request.OnewayDeparture },
                        To = new Location { Value = request.OnewayDestination }
                    }
                }
                        }
                    }
                };

                // Step 2: Serialize the Travelport request to JSON
                var requestContent = JsonConvert.SerializeObject(travelportRequest);

                // Step 3: Prepare the HTTP client and send the request
                var client = _httpClientFactory.CreateClient();
                var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://api.pp.travelport.com/11/air/catalog/search/catalogproductofferings") // Replace with actual endpoint
                {
                    Content = new StringContent(requestContent, Encoding.UTF8, "application/json")
                };

                // Add headers if necessary
                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJkaXIiLCJlbmMiOiJBMTI4Q0JDLUhTMjU2IiwianRpIjoiY3UzNWJxMWZpam9pIn0..8tlyIyEtzdy45CPZst-gaQ.Av1WNlCC0JcsDkKJGFEghVQtsBnAijGDYq6BaMt7bJAuc8A6FFvWuCnQtLQ0743MnT72m9dqwWch15Oqa9ROP8dUJjaovJqJ8Is_Dcwb77likRmIKh5G0gZ52fu1nmymxSqVR1VeMRbW8ZFeTWk_IB4eGnqn2EHFHXuVQi_jJhXYDZpsxd8uMO9Ih5xwT3H-zqt84VwkYRxmShyk_q_zLggY4apxnY2OoGK2TzhAr6e9JLgS9gpPzMme_3dg6T4NBXhXUm5X99dbsz3OBhCq0aHTSHn9ZLnbCbS-jU5bpEJmkfEtkrfKy42nZ07WjPw_Se4Zankyhkl_cGl80QR-oxN3etIQnn29rU3uJgojcbZwNwRUKxzlUG9uIpttkz9RDtMzjDWqwbBlnn6sc2TXEFx0lZsPvhQIARzb-paYqe5x-wSPmMXbDJLCz-SB-y5CY-SJ5cZsD3XHOXUIyaLVMcLFZZeeXWCBiEnxqXLgZshqUbNcwqSeYriOmssGun1NzfEMxuh3lkklbjsdBKNQBhtDvyraaraiQMjPB3VAJ2Vw85bgQRShvMwgReJ6MlaIod9ZO6s_y4S3ImzEPVZRh0Vpt-U1jM_kqa_XCJ_2jgS2kdDyHdPwMSdsc6dyJPe-yMW1C8aVwkWztCtMo5j_MD6sUrPL572pQ3ReByLR2Pj7eNXg3hq0TmYxNm773hl9JBvkAh3kfDGGuq6eCHuG8HiyZMOypiF9bMVxh2AwZWZjzOyOzd88ZHsWfWVkrC8UQrz5O1poHIt7l8I4zs13uDax3Y5Mf4LXEKT24_87qdoB_jIT8cUsPWJWZum4uAVny_nEDhhFnI7c0_GsHKlsyLO29whapxWAjvAo3m0h6l6nHwmP1JeOjLN3me21bHCd98oA2HkqWqp1D8WK_ytLEMWDbFQHsh3u6KFF40wGslgF0bF3p7PMHX_0eMqomIJz7EqQxYNC8puKBrZ37pI1RTGEoxKIaAHzfXjfSGCwbL48fBqLOr4opQS1m5NzEuF24xJPePu1p_43xm4ytI-WHX0rvPFppNEJKWci0et1ZF-xXFRQjKFLh5TJzOS8QS-UaeJtOPF5pAKYVxeLsQMDn_e_tRrRb9HUOSdxpewailzTzMnu6bR6Fv-zlDLc3RM1Bx4x8oOLQMu-rGkyhiFT9cWeTgiguF2gWpPlfF2ZjIq3wpslSFGEd2gUSHe1VQvlU9yL3TG3mL68MUmlkxvslfPQWGjJccXC814QoXtubJXU1Qfm6jzxEOub9OB1twCGYcrFSaqFuWzoAbz2Bg-Xknq4BRvGjOthTRg8XINFce5ld_WvWxNdxxhDj_S2z14ODaq8DxOk0RkzXrBRPie2AHjm3au-x9CoEUL7NvHH4W0qhren1sJHCIxl5-9o6TMq1yiPSmS5hrrucXDIxNfeODCglAgAKHQk7OCT37TYRroQ2TAq4DfO0SL4PSxnYJ8IyjaSpyTJaonofTp0guLdekRkgxRqEh0QQgLSQFCoPvVYqnp4BhrMd7hU85JU_CGjbM9Q_cBeLAtini5rDKnDyBrlZOfjmsmPhIDKEpkrbGJAnpFyZLd3snQ4odS8b5AWd0kdvz_AfMq9l5iwoxuXE2KzJSb8ndDwZPDqy2Pq4vWuyGdUCo7oL_eezzbmyEC1U1NjIPIWof6IGBE31zqJtzXWwWlafiuh78qWgTo2vRGGMjIPkCCheczIynW6H2ywGmL4WGpqlTER3ynsIAvmRyCq-j7CRMAdr4NtBEmb0QDOiXAdPvZHcaWxWUl5YLohODZBy5hmHZvRKGHzdt1kRdhwCUw9fDHscjewu8oHdxqLujlEPxJRJBpqGZEPfcXSK92NNFJ05NQZcAaJouPF-z-Xvxs8r320Hr0hbBsxkyQsgmc6Jttj99XWFhZkc1NxERQE8615HIwtUw5iyafqA4YabmYhs0PFVklCRwTKFG3wWxm37e7udhZ5bGh9HyazVF5Ur6CXGfZDePD5MqjGQF1a9fr7USi5cHvr2vfHguPcewS2aX5G71N4soeP72ZILXOWDRsIjF9XTVSZJs1F4pUADuJlsvp62umGCvtKpVWff2SQN5pV7mTmw3JvxAS76wOkvB4whHWjjJBv3yLsmyCmy0S8whAyasOFgq11bGxAJzv_ZkZOZ-folDBhYPPL332zNWiOg1cVuYDlm_6BqJym5uNdnTr5UVLa2Bg7i4dscbYqFlRfRAg6DmudrI9pSHWbVBNvIvYUnl8JWduKofXtVisCLLTbmJGMfWRTLmfhSNwvbg0nbkhd6JrVFS82CLnOOsgyBFZistBIegWm8YYgruc6LBA1OyjTAaA1CmHUEhlwUrotPAEsLk9xD9mCK-XATFs9yaMDjhqgc_4Lnlv_gFnhOs1HdNK950tddorYGf_eFcgaeuzskVh0AiPsGbdNIFNT1HBnjcyj2kXOJAs_-q1ZB2u_2X62p3qqSy3rEPBf0-1O-Wbfhri8pm_3waJJ65u5qluwikDsVZf8n1UhUhcsVOijQgWiyV0XsTV3yA9m4PvSDpqJ5trGbJH-Ifx0zES4dWXuqJofOzoSUqEJDaqSF0cM3Ls-4GwvcW9ylDdorAFGbO8h8pjyDEL3EYMucJovV2R__3At99se94AhHd1h4XdcOQbCw1-VH04.2LXfzDC6eLhnLb4q_SndhQ"); // Replace with actual token if needed

                // Add custom headers
                httpRequestMessage.Headers.Add("Accept", "application/json"); // Add custom header

                // You can also add other headers if needed
                httpRequestMessage.Headers.Add("XAUTH_TRAVELPORT_ACCESSGROUP", "7C6A54F8-78FF-458E-909E-194900761899");
                httpRequestMessage.Headers.Add("Accept-Version", "11"); // Add custom header
                httpRequestMessage.Headers.Add("Content-Version", "11"); // Add custom header
                httpRequestMessage.Headers.Add("taxBreakDown", "true"); // Add custom header

                var response = await client.SendAsync(httpRequestMessage);

                // Capture the raw response body as a string
                var responseBody = await response.Content.ReadAsStringAsync();

                // Check if the response is successful
                if (response.IsSuccessStatusCode)
                {
                    // Log or print the raw response body
                    Console.WriteLine("Raw Response Body: " + responseBody);

                    // Deserialize and return the response if needed
                    return Ok(JsonConvert.DeserializeObject(responseBody)); // Return the Travelport API response
                }
                else
                {
                    // Log or print the raw error response
                    Console.WriteLine("Raw Error Response: " + responseBody);

                    return StatusCode((int)response.StatusCode, $"Error from Travelport API: {responseBody}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }


        // Endpoint for handling Return Flight Request
        [HttpPost("return")]
        public IActionResult BookReturnFlight([FromBody] ReturnFlightRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Process the return flight booking logic here
            return Ok("Return flight booked successfully!");
        }
    }
}
