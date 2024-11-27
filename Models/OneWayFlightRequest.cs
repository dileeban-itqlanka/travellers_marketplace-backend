using Microsoft.Extensions.Diagnostics.HealthChecks;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace ITQLankaAPI.Models
{
    public class OneWayFlightRequest
    {
        [JsonProperty("onewaydeparture")]
        public string OnewayDeparture { get; set; }

        [JsonProperty("onewaydestination")]
        public string OnewayDestination { get; set; }

        [JsonProperty("onewaydepartureDate")]
        public string OnewayDepartureDate { get; set; } // ISO 8601 format, e.g., "2024-11-22T18:30:00.000Z"

        [JsonProperty("onewayflexibility")]
        public int OnewayFlexibility { get; set; }

        [JsonProperty("onewaydirectFlights")]
        public bool OnewayDirectFlights { get; set; }

        [JsonProperty("passengers")]
        public PassengerInfo Passengers { get; set; }

        [JsonProperty("selectedClass")]
        public string SelectedClass { get; set; }

        [JsonProperty("departureDate")]
        public string DepartureDate { get; set; }
    }


    public class PassengerInfo
    {
        [JsonProperty("adult")]
        public int Adult { get; set; }

        [JsonProperty("child")]
        public int Child { get; set; }

        [JsonProperty("infant")]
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
