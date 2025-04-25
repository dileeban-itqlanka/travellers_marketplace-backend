using ITQLankaAPI.Data;
using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;


namespace ITQLankaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        //private readonly DBContext _context;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            //_context = context;
        }

        [HttpPost("authorize")]
        public async Task<IActionResult> Authorize([FromBody] AuthorizeRequest request)
        {
            // Fetch the credentials based on the PCC
            //var credentials = await _context.ApiCredentials
            //    .FirstOrDefaultAsync(c => c.PCC == request.PCC);

            //if (credentials == null)
            //{
            //    return NotFound("Credentials not found for the provided PCC.");
            //}

            // Now that we have the credentials, we'll call the main API
            var result = await CallMainApiAsync();

            return Ok(result);
        }

        // Endpoint for inserting API credentials
        [HttpPost("add-credentials")]
        //public async Task<IActionResult> AddCredentials([FromBody] ApiCredentials request)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    // Ensure that no duplicate PCC exists
        //    var existingCredentials = await _context.ApiCredentials
        //        .FirstOrDefaultAsync(c => c.PCC == request.PCC);

        //    if (existingCredentials != null)
        //    {
        //        return Conflict("Credentials for the provided PCC already exist.");
        //    }

        //    // Insert new credentials into the database
        //    _context.ApiCredentials.Add(request);
        //    await _context.SaveChangesAsync();

        //    return CreatedAtAction(nameof(GetCredentials), new { pcc = request.PCC }, request);
        //}

        // Endpoint for retrieving credentials based on PCC
        //[HttpGet("credentials/{pcc}")]
        //public async Task<IActionResult> GetCredentials(string pcc)
        //{
        //    var credentials = await _context.ApiCredentials
        //        .FirstOrDefaultAsync(c => c.PCC == pcc);

        //    if (credentials == null)
        //    {
        //        return NotFound("Credentials not found for the provided PCC.");
        //    }

        //    return Ok(credentials);
        //}

        public async Task<string> CallMainApiAsync()
        {
            var httpClient = _httpClientFactory.CreateClient();
            var requestData = new Dictionary<string, string>
            {
                { "grant_type", "password" },
                { "client_id", "travelportAPI-3aE4IEx0DDM51dltT45Ab15f" },
                { "client_secret", "e80c89f8cd9fba2fbd9629091f5f403e1e6162e8" }, // Ensure string
                { "username", "TP80632436" },
                { "password", "aek7gNOb" } // Ensure string
            };

            var formContent = new FormUrlEncodedContent(requestData);

            var response = await httpClient.PostAsync("https://oauth.pp.travelport.com/oauth/oauth20/token", formContent);
            var currentTimestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

            if (response.IsSuccessStatusCode)
            {
                var apiResponse = await response.Content.ReadAsStringAsync();
                var jsonObject = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(apiResponse);
                jsonObject["fetchTime"] = currentTimestamp;

                var updatedResponse = Newtonsoft.Json.JsonConvert.SerializeObject(jsonObject, Newtonsoft.Json.Formatting.Indented);

                // Get Set-Cookie from upstream API
                if (response.Headers.TryGetValues("Set-Cookie", out var cookieValues))
                {
                    Response.Headers.Append("Set-Cookie", string.Join("; ", cookieValues));
                }

                return updatedResponse;
            }
            else
            {
                var errorResponse = await response.Content.ReadAsStringAsync();
                return $"Error 500: {errorResponse}";
            }
        }

        //private async Task<string> CallMainApiAsync()
        //{
        //    // Here, you'll call the main API using the stored credentials
        //    var httpClient = _httpClientFactory.CreateClient();

        //    var requestData = new Dictionary<string, string>
        //    {
        //        { "grant_type", "password" },
        //        { "client_id", "travelportAPI-3aE4IEx0DDM51dltT45Ab15f" },
        //        { "client_secret", "e80c89f8cd9fba2fbd9629091f5f403e1e6162e8" }, // Ensure string
        //        { "username", "TP80632436" },
        //        { "password", "aek7gNOb" } // Ensure string
        //    };

        //    var formContent = new FormUrlEncodedContent(requestData);

        //    // Send the request
        //    var response = await httpClient.PostAsync("https://oauth.pp.travelport.com/oauth/oauth20/token", formContent);
        //    // Get the current timestamp for the response
        //    var currentTimestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

        //    if (response.IsSuccessStatusCode)
        //    {
        //        // If successful, include the current time in the response
        //        var apiResponse = await response.Content.ReadAsStringAsync();

        //        // Parse and add the fetchTime property
        //        var jsonObject = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(apiResponse);
        //        jsonObject["fetchTime"] = currentTimestamp;

        //        // Serialize back to JSON
        //        var updatedResponse = Newtonsoft.Json.JsonConvert.SerializeObject(jsonObject, Newtonsoft.Json.Formatting.Indented);

        //        return updatedResponse;
        //    }
        //    else
        //    {
        //        var errorResponse = await response.Content.ReadAsStringAsync();
        //        return $"Error: {response.StatusCode} - {errorResponse}";
        //    }
        //}

        // Helper function to ensure conversion to string
        private string m(object value)
        {
            if (value is byte[] byteArray)
            {
                return Convert.ToBase64String(byteArray); // Encode byte[] as Base64 string
            }

            return value?.ToString() ?? string.Empty; // Convert to string or return empty string if null
        }


    }
}
