using ITQLankaAPI.Models;
using ITQLankaAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http.Headers;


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
        public async Task<IActionResult> BookOneWayFlight([FromBody] OneWayFlightRequest request, [FromHeader(Name = "Authorization")] string authorizationHeader)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var response = await _catalogService.SendCatalogSearchRequestAsync(request, authorizationHeader);
                return Ok(response);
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
