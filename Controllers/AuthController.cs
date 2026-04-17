using ITQLankaAPI.Data;
using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;


namespace ITQLankaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly DBContext _context;
        private readonly IConfiguration _config;

        public AuthController(IHttpClientFactory httpClientFactory, DBContext context, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
            _config = config;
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
            var result = await CallMainApiAsync();

            return Ok(result);
        }

        // Endpoint for inserting API credentials
        [HttpPost("add-credentials")]
        public async Task<IActionResult> AddCredentials([FromBody] ApiCredentialsDto request)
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
            var credentials = new ApiCredentials
            {
                PCC = request.PCC,
                ClientId = request.ClientId,
                Username = request.Username,

                // 2. This works ONLY if request.ClientSecret is a string (from the DTO)
                ClientSecret = System.Text.Encoding.UTF8.GetBytes(request.ClientSecret ?? ""),
                Password = System.Text.Encoding.UTF8.GetBytes(request.Password ?? ""),
                XauthTravelportAccessgroup = request.XauthTravelportAccessgroup ?? "" ,
            };
            // Insert new credentials into the database
            _context.ApiCredentials.Add(credentials);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCredentials), new { pcc = request.PCC }, request);
        }

        //Endpoint for retrieving credentials based on PCC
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

        private async Task<string> CallMainApiAsync()
        {
            var httpClient = _httpClientFactory.CreateClient();

            var credentials = await _context.ApiCredentials.FirstOrDefaultAsync();

            string dbClientSecret = Encoding.UTF8.GetString(credentials.ClientSecret);
            string dbPassword = Encoding.UTF8.GetString(credentials.Password);

            var requestData = new Dictionary<string, string>
            {
                { "grant_type", "password" },
                { "client_id", credentials.ClientId },
                { "client_secret", dbClientSecret },
                { "username", credentials.Username },
                { "password", dbPassword }
            };

            var formContent = new FormUrlEncodedContent(requestData);
            var response = await httpClient.PostAsync("https://auth.pp.travelport.net/oauth/token", formContent);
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

        public class ApiCredentialsDto
        {
            public string PCC { get; set; }
            public string ClientId { get; set; }
            public string ClientSecret { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
            public string XauthTravelportAccessgroup { get; set; } // ← ADD THIS
        }
    }
}
