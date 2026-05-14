using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ITQLankaAPI.Data;
using ITQLankaAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Reflection.Metadata;
using System.Text.RegularExpressions;

namespace ITQLankaAPI.AdminController
{
    [Route("api/[controller]")]
    [ApiController]
    public class CMSController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly DBContext _context;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;
        private static List<BlogPost> _posts = new List<BlogPost>();


        public CMSController(IHttpClientFactory httpClientFactory, DBContext context, IConfiguration config, IWebHostEnvironment env)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
            _config = config;
            _env = env;
        }

        [HttpPost("addcms")]
        public async Task<IActionResult> CreateBlog([FromBody] BlogPostDto blogDto)
        {
            if (blogDto == null || string.IsNullOrEmpty(blogDto.Base64Image))
                return BadRequest("Invalid data.");

            // Extract file data
            var base64Data = Regex.Match(blogDto.Base64Image, @"data:image/(?<type>.+?);base64,(?<data>.+)").Groups["data"].Value;
            var fileExt = Regex.Match(blogDto.Base64Image, @"data:image/(?<type>.+?);base64").Groups["type"].Value;
            var fileName = Guid.NewGuid().ToString() + "." + fileExt;
            var webRootPath = _env.WebRootPath;

            if (string.IsNullOrEmpty(webRootPath))
            {
                webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            var uploadPath = Path.Combine(webRootPath, "Uploads");

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fullPath = Path.Combine(uploadPath, fileName);
            byte[] imageBytes = Convert.FromBase64String(base64Data);
            await System.IO.File.WriteAllBytesAsync(fullPath, imageBytes);

            // Save to DB
            var blog = new BlogPost
            {
                Title = blogDto.Title,
                Description = blogDto.Description,
                Price = blogDto.Price,
                ImageUrl = Path.Combine("Uploads", fileName).Replace("\\", "/") // For frontend use
            };

            _context.Blogs.Add(blog);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Blog created", blogId = blog.Id });
        }

        [HttpGet("fetchcms")]
        public async Task<IActionResult> GetAllBlogs()
        {
            var blogs = await _context.Blogs.ToListAsync();
            var blogList = new List<object>();

            var webRootPath = _env.WebRootPath;

            if (string.IsNullOrEmpty(webRootPath))
            {
                webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            foreach (var blog in blogs)
            {
                string imageUrl = blog.ImageUrl?.TrimStart('/', '\\') ?? "";

                string fullPath = Path.Combine(
                    webRootPath,
                    imageUrl.Replace("/", Path.DirectorySeparatorChar.ToString())
                );

                string base64Image = "";

                if (System.IO.File.Exists(fullPath))
                {
                    var bytes = await System.IO.File.ReadAllBytesAsync(fullPath);
                    var ext = Path.GetExtension(fullPath).TrimStart('.');

                    base64Image = $"data:image/{ext};base64,{Convert.ToBase64String(bytes)}";
                }

                blogList.Add(new
                {
                    blog.Id,
                    blog.Title,
                    blog.Description,
                    blog.Price,
                    Base64Image = base64Image,
                    blog.CreatedAt
                });
            }

            return Ok(blogList);
        }

        [HttpDelete("deletecms/{id}")]
        public async Task<IActionResult> DeleteBlog(int id)
        {
            var blog = await _context.Blogs.FindAsync(id);

            if (blog == null)
                return NotFound("Blog not found.");

            // Construct full image path
            string fullPath = Path.Combine(_env.WebRootPath, blog.ImageUrl);

            // Delete image file if it exists
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            // Remove blog from DB
            _context.Blogs.Remove(blog);
            await _context.SaveChangesAsync();

            return Ok("Blog and associated image deleted successfully.");
        }

    }
}
