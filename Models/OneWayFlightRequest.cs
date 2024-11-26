using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.ComponentModel.DataAnnotations;

namespace ITQLankaAPI.Models
{
    public class OneWayFlightRequest
    {
 
            public string OnewayDeparture { get; set; }
            public string OnewayDestination { get; set; }
            public string OnewayDepartureDate { get; set; } // ISO 8601 format, e.g., "2024-11-22T18:30:00.000Z"
            public int OnewayFlexibility { get; set; }
            public bool OnewayDirectFlights { get; set; }
            public PassengerInfo Passengers { get; set; }
            public string SelectedClass { get; set; }
            public string DepartureDate { get; set; }
        

    }

    public class PassengerInfo
    {
        public int Adult { get; set; }
        public int Child { get; set; }
        public int Infant { get; set; }
    }

    public class PassengerDetails
    {
        [Range(1, int.MaxValue, ErrorMessage = "At least one adult passenger is required.")]
        public int Adult { get; set; } = 1;

        [Range(0, int.MaxValue)]
        public int Child { get; set; } = 0;

        [Range(0, int.MaxValue)]
        public int Infant { get; set; } = 0;
    }

}
