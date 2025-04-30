using Microsoft.EntityFrameworkCore;
using ITQLankaAPI.Models;
using System;

namespace ITQLankaAPI.Data
{
    public class DBContext : DbContext
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options) { }
        public DbSet<BookingLimit> Booking_Limits { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<Markup> Markups { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<UserPreference> UserPreferences { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<BlogPost> Blogs { get; set; }
        public DbSet<Booking> Bookings { get; set; }
    }

    public class Booking
    {
        public int BookingID { get; set; }

        public string TripType { get; set; }

        public string Origin { get; set; }

        public string Destination { get; set; }

        public int Passengers { get; set; }

        public string PNR { get; set; }

        public decimal Amount { get; set; }

        public DateTime? BookingDate { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
