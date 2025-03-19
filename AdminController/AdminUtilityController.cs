using ITQLankaAPI.Data;
using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ITQLankaAPI.AdminController
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminUtilityController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly DBContext _context;

        public AdminUtilityController(IHttpClientFactory httpClientFactory, DBContext context)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
        }

        [HttpGet("limits")]
        public async Task<ActionResult<IEnumerable<BookingLimit>>> GetBookingLimits()
        {
            return await _context.Booking_Limits.ToListAsync();
        }

        [HttpDelete("limits/{id}")]
        public async Task<IActionResult> DeleteLimit(int id)
        {
            var limit = await _context.Booking_Limits.FindAsync(id);
            if (limit == null)
            {
                return NotFound();
            }

            _context.Booking_Limits.Remove(limit);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("limits")]
        public async Task<IActionResult> AddBookingLimit([FromBody] BookingLimit bookingLimit)
        {
            if (bookingLimit == null)
            {
                return BadRequest("Invalid data.");
            }

            if (bookingLimit.Effective_From < new DateTime(1753, 1, 1))
            {
                return BadRequest("Effective_From is out of range.");
            }
            if (bookingLimit.Effective_To.HasValue && bookingLimit.Effective_To < new DateTime(1753, 1, 1))
            {
                return BadRequest("Effective_To is out of range.");
            }

            try
            {
                _context.Booking_Limits.Add(bookingLimit);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetBookingLimits), new { id = bookingLimit.ID }, bookingLimit);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error saving data: {ex.Message}");
            }
        }

        [HttpGet("promotions")]
        public async Task<ActionResult<IEnumerable<Promotion>>> GetPromotions()
        {
            return await _context.Promotions.ToListAsync();
        }

        [HttpDelete("promotions/{id}")]
        public async Task<IActionResult> DeletePromotions(int id)
        {
            var promotions = await _context.Promotions.FindAsync(id);
            if (promotions == null)
            {
                return NotFound();
            }

            _context.Promotions.Remove(promotions);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("promotions")]
        public async Task<IActionResult> AddPromotions([FromBody] Promotion promotions)
        {
            if (promotions == null)
            {
                return BadRequest("Invalid data.");
            }

            if (promotions.Effective_From < new DateTime(1753, 1, 1))
            {
                return BadRequest("Effective_From is out of range.");
            }
            if (promotions.Effective_To.HasValue && promotions.Effective_To < new DateTime(1753, 1, 1))
            {
                return BadRequest("Effective_To is out of range.");
            }
            try
            {
                _context.Promotions.Add(promotions);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetPromotions), new { id = promotions.ID }, promotions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error saving data: {ex.Message}");
            }
        }

        [HttpGet("markup")]
        public async Task<ActionResult<IEnumerable<Markup>>> GetMarkup()
        {
            return await _context.Markups.ToListAsync();
        }


        [HttpDelete("markup/{id}")]
        public async Task<IActionResult> DeleteMarkup(int id)
        {
            var markup = await _context.Markups.FindAsync(id);
            if (markup == null)
            {
                return NotFound();
            }

            _context.Markups.Remove(markup);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("markup")]
        public async Task<IActionResult> AddMarkup([FromBody] Markup markups)
        {
            if (markups == null)
            {
                return BadRequest("Invalid data.");
            }

            if (markups.Effective_From < new DateTime(1753, 1, 1))
            {
                return BadRequest("Effective_From is out of range.");
            }
            if (markups.Effective_To.HasValue && markups.Effective_To < new DateTime(1753, 1, 1))
            {
                return BadRequest("Effective_To is out of range.");
            }
            try
            {
                _context.Markups.Add(markups);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetPromotions), new { id = markups.ID }, markups);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error saving data: {ex.Message}");
            }
        }

        [HttpGet("customer")]
        public async Task<ActionResult<IEnumerable<Customer>>> GetCustomer()
        {
            return await _context.Customers.ToListAsync();
        }

        [HttpGet("content")]
        public async Task<ActionResult<IEnumerable<UserPreference>>> GetContent()
        {
            return await _context.UserPreferences.ToListAsync();
        }

        [HttpPut("content/{Id}")]
        public async Task<IActionResult> UpdateUserContentType(int Id, [FromBody] UserPreference request)
        {
            var userPreference = await _context.UserPreferences.FindAsync(Id);
            if (userPreference == null)
            {
                return NotFound();
            }

            userPreference.ContentType = request.ContentType;
            userPreference.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(userPreference);
        }

        [HttpPut("contentHx/{Id}")]
        public async Task<IActionResult> UpdateHxValue(int Id, [FromBody] UserPreference request)
        {
            var userPreference = await _context.UserPreferences.FindAsync(Id);
            if (userPreference == null)
            {
                return NotFound();
            }

            userPreference.Hx = request.Hx;
            userPreference.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(userPreference);
        }

    }
}
