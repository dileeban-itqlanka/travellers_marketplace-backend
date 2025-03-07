using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using ITQLankaAPI.Models;
using System;
using ITQLankaAPI.Data;

namespace ITQLankaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AirportController : ControllerBase
    {
        private readonly DBContext _context;

        public AirportController(DBContext context)
        {
            _context = context;
        }

        // GET: api/airport
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Airports>>> GetAirports()
        //{
        //    return await _context.Airports.ToListAsync();
        //}
    }
}
