using ITQLankaAPI.Data;
using ITQLankaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ITQLankaAPI.AdminController
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminUtilityController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly DBContext _context;
        private readonly IConfiguration _config;


        public AdminUtilityController(IHttpClientFactory httpClientFactory, DBContext context, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
            _config = config;
        }

        [HttpGet("limits")]
        public async Task<ActionResult<IEnumerable<BookingLimit>>> GetBookingLimits()
        {
            return await _context.Booking_Limits.ToListAsync();
        }

        [HttpGet("booking")]
        public async Task<ActionResult<IEnumerable<Booking>>> GetBookings()
        {
            return await _context.Bookings.ToListAsync();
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

            // Only validate date range if values are actually provided
            if (markups.Effective_From.HasValue && markups.Effective_From < new DateTime(1753, 1, 1))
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
                return CreatedAtAction(nameof(GetMarkup), new { id = markups.ID }, markups);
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

        public static class PasswordHelper
        {
            public static string HashPassword(string password, string salt)
            {
                using var sha256 = SHA256.Create();
                var combined = Encoding.UTF8.GetBytes(password + salt);  // Concatenate password and salt
                var hash = sha256.ComputeHash(combined);  // Hash the combined string
                return BitConverter.ToString(hash).Replace("-", "").ToLower();  // Convert hash to hexadecimal string
            }

            // Method to generate a new salt
            public static string GenerateSalt()
            {
                return Guid.NewGuid().ToString(); // Generates a random salt (UUID)
            }
        }

        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] SignupRequest request)
        {
            // Check if the user already exists in the database
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (existingUser != null)
                return BadRequest(new { message = "Email is already taken" });

            // Generate a salt for the password
            var salt = PasswordHelper.GenerateSalt();

            // Hash the password with the generated salt
            var hashedPassword = PasswordHelper.HashPassword(request.Password, salt);

            // Create a new user object
            var newUser = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = hashedPassword,
                Salt = salt,
                Role = request.Role ?? "User", // Default role to 'User' if not provided
                CreatedAt = DateTime.UtcNow
            };

            // Insert the new user into the database
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User registered successfully" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // Retrieve the user from the database
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            // Check if the user exists
            if (user == null)
                return Unauthorized(new { message = "Invalid email or password" });

            // Hash the entered password with the stored salt
            var hashedInput = PasswordHelper.HashPassword(request.Password, user.Salt);

            // Compare the hashed input password with the stored password hash
            if (hashedInput != user.PasswordHash)
                return Unauthorized(new { message = "Invalid email or password" });

            // Generate the JWT token if the password is correct
            var token = GenerateJwtToken(user);

            return Ok(new LoginResponse
            {
                Token = token,
                Username = user.Username,
                Role = user.Role
            });
        }
        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var labels = new List<string>();
                var bookingsData = new List<int>();
                var frequentFlightsData = new List<int>();
                var siteActivityData = new List<int>();

                var currentDate = DateTime.UtcNow;

                // Loop through the last 6 months (e.g., Oct to Mar)
                for (int i = 5; i >= 0; i--)
                {
                    var targetMonth = currentDate.AddMonths(-i);
                    labels.Add(targetMonth.ToString("MMM")); // Formats as "Jan", "Feb", etc.

                    // 1. Get ACTUAL Bookings from your database for this month
                    int monthlyBookings = await _context.Bookings
                        .CountAsync(b => b.BookingDate != null &&
                                         b.BookingDate.Value.Year == targetMonth.Year &&
                                         b.BookingDate.Value.Month == targetMonth.Month);

                    bookingsData.Add(monthlyBookings);

                    // 2. Simulated Data for Searches & Activity
                    // (Replace these with actual queries if you create tables for them later)

                    // Assume you get about 4 flight searches for every 1 actual booking
                    frequentFlightsData.Add(monthlyBookings == 0 ? 15 : monthlyBookings * 4);

                    // Assume you get about 12 random site visitors for every 1 actual booking
                    siteActivityData.Add(monthlyBookings == 0 ? 45 : monthlyBookings * 12);
                }

                // Return the exact JSON structure your Angular component is expecting
                return Ok(new
                {
                    labels = labels,
                    frequentFlights = frequentFlightsData,
                    siteActivity = siteActivityData,
                    bookings = bookingsData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while fetching dashboard stats: {ex.Message}");
            }
        }


        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
