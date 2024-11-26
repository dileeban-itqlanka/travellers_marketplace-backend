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
        private readonly DBContext _context;

        public AuthController(IHttpClientFactory httpClientFactory, DBContext context)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
        }

        [HttpPost("authorize")]
        public async Task<IActionResult> Authorize([FromBody] AuthorizeRequest request)
        {
            // Fetch the credentials based on the PCC
            var credentials = await _context.ApiCredentials
                .FirstOrDefaultAsync(c => c.PCC == request.PCC);

            if (credentials == null)
            {
                return NotFound("Credentials not found for the provided PCC.");
            }

            // Now that we have the credentials, we'll call the main API
            var result = await CallMainApiAsync(credentials);

            return Ok(result);
        }

        // Endpoint for inserting API credentials
        [HttpPost("add-credentials")]
        public async Task<IActionResult> AddCredentials([FromBody] ApiCredentials request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Ensure that no duplicate PCC exists
            var existingCredentials = await _context.ApiCredentials
                .FirstOrDefaultAsync(c => c.PCC == request.PCC);

            if (existingCredentials != null)
            {
                return Conflict("Credentials for the provided PCC already exist.");
            }

            // Insert new credentials into the database
            _context.ApiCredentials.Add(request);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCredentials), new { pcc = request.PCC }, request);
        }

        // Endpoint for retrieving credentials based on PCC
        [HttpGet("credentials/{pcc}")]
        public async Task<IActionResult> GetCredentials(string pcc)
        {
            var credentials = await _context.ApiCredentials
                .FirstOrDefaultAsync(c => c.PCC == pcc);

            if (credentials == null)
            {
                return NotFound("Credentials not found for the provided PCC.");
            }

            return Ok(credentials);
        }
        private async Task<string> CallMainApiAsync(ApiCredentials credentials)
        {
            // Here, you'll call the main API using the stored credentials
            var httpClient = _httpClientFactory.CreateClient();

            // Prepare the data to send as application/x-www-form-urlencoded
            //var requestData = new Dictionary<string, string>
            //{
            //    { "grant_type", "password" },
            //    { "client_id", credentials.ClientId },
            //    { "client_secret", ConvertToString(credentials.ClientSecret) }, // Ensure string
            //    { "username", credentials.Username },
            //    { "password", ConvertToString(credentials.Password) } // Ensure string
            //};

            var requestData = new Dictionary<string, string>
            {
                { "grant_type", "password" },
                { "client_id", "pp-kH0ohIzwAvbNKDZlV0JraPKQCKB8csxuJDVFy3ND" },
                { "client_secret", "2656af14b365ae2ae20d45aa820bd54814dcd84b23b42a987280b662ce6a0953" }, // Ensure string
                { "username", "TP22497906" },
                { "password", "XgxNZ9Fm" } // Ensure string
            };

            var formContent = new FormUrlEncodedContent(requestData);

            // Send the request
            var response = await httpClient.PostAsync("https://oauth.pp.travelport.com/oauth/oauth20/token", formContent);

            // Check if the response is successful
            if (response.IsSuccessStatusCode)
            {
                // If successful, return the API response
                var apiResponse = await response.Content.ReadAsStringAsync();
                return apiResponse;
            }
            else
            {
                // If not successful, capture and return the error message
                var errorResponse = await response.Content.ReadAsStringAsync();
                return $"Error: {response.StatusCode} - {errorResponse}";
            }
        }

        // Helper function to ensure conversion to string
        private string ConvertToString(object value)
        {
            if (value is byte[] byteArray)
            {
                return Convert.ToBase64String(byteArray); // Encode byte[] as Base64 string
            }

            return value?.ToString() ?? string.Empty; // Convert to string or return empty string if null
        }


    }
}
