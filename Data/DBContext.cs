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
        public DbSet<ITQLankaAPI.Models.Airports> Airports { get; set; }
        public DbSet<ITQLankaAPI.Models.ApiCredentials> ApiCredentials { get; set; }
    }

    public class Booking
    {
        public int BookingID { get; set; }

        public required string TripType { get; set; }

        public required string Origin { get; set; }

        public required string Destination { get; set; }

        public int Passengers { get; set; }

        public required string PNR { get; set; }

        public decimal Amount { get; set; }

        public DateTime? BookingDate { get; set; }

        public string BookingTime { get; set; }

        public DateTime? CreatedAt { get; set; }
    }

    public class ReservationRoot
    {
        public required ReservationResponse ReservationResponse { get; set; }
    }

    public class ReservationResponse
    {
        public required Reservation Reservation { get; set; }
    }

    public class Reservation
    {
        public required List<Traveler> Traveler { get; set; }
        public required List<Offer> Offer { get; set; }
        public required List<Receipt> Receipt { get; set; }
        public required ReservationDisplaySequence ReservationDisplaySequence { get; set; } // ✅ Add this
    }

    public class ReservationDisplaySequence
    {
        public required List<DisplaySequence> DisplaySequence { get; set; }
    }

    public class DisplaySequence
    {
        public required int displaySequence { get; set; }
        public required string OfferRef { get; set; }
        public required string ProductRef { get; set; }
        public required int Sequence { get; set; }
    }

    public class Traveler
    {
        public required string passengerTypeCode { get; set; }
        public required string prefix { get; set; }
    }

    public class Offer
    {
        public required List<Product> Product { get; set; }
        public required Price Price { get; set; }
    }


    public class FlightSegment
    {
        public required Flight Flight { get; set; }
    }


    public class Price
    {
        public decimal TotalPrice { get; set; }
    }

    public class Receipt
    {
        public required Confirmation Confirmation { get; set; }
    }

    public class Confirmation
    {
        public required Locator Locator { get; set; }
    }

    public class Locator
    {
        public required string value { get; set; }
    }
}
