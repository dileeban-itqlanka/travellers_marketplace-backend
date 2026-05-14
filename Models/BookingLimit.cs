using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ITQLankaAPI.Models
{
    public class BookingLimit
    {
        public int ID { get; set; }
        public string Limit_Type { get; set; }
        public string Restriction_Type { get; set; }
        public string Applies_To_Destination { get; set; }
        public string Applies_To_Airline { get; set; }
        public decimal? Price_Range_From { get; set; }
        public decimal? Price_Range_To { get; set; }
        public DateTime? Effective_From { get; set; }
        public DateTime? Effective_To { get; set; }
    }

    public class Promotion
    {
        public int ID { get; set; }  // Auto-incremented unique ID
        public string Promo_Name { get; set; }
        public string Promo_Type { get; set; } 
        public decimal Amount { get; set; } // Promotion amount (e.g., 10.00, 50.00, etc.)
        public string Applies_To_Destination { get; set; }
        public string Applies_To_Airline { get; set; }
        public decimal? Price_Range_From { get; set; } // Minimum price range
        public decimal? Price_Range_To { get; set; } // Maximum price range
        public DateTime? Effective_From { get; set; } // Start date of the promotion
        public DateTime? Effective_To { get; set; } // End date (NULL means ongoing)
    }

    public class Markup
    {
        public int ID { get; set; }
        public string Markup_Name { get; set; }
        public string Markup_Type { get; set; }
        public decimal Value { get; set; }
        public string? Applies_To_Destination { get; set; }
        public string? Applies_To_Airline { get; set; }
        public decimal? Price_Range_From { get; set; }
        public decimal? Price_Range_To { get; set; }
        public DateTime? Effective_From { get; set; }   // changed to nullable
        public DateTime? Effective_To { get; set; }
    }

    public class Customer
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string Contact { get; set; }
        public DateTime? BookingDate { get; set; }
        public string Email { get; set; }
    }
    public class UserPreference
    {
        public int Id { get; set; }
        public string? ContentType { get; set; }  // Nullable string
        public DateTime UpdatedAt { get; set; }
        public int? Hx { get; set; }  // Nullable int
    }

}
