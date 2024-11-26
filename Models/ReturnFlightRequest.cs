using System.ComponentModel.DataAnnotations;

namespace ITQLankaAPI.Models
{
    public class ReturnFlightRequest
    {
        [Required]
        public string ReturnDeparture { get; set; }

        [Required]
        public string ReturnDestination { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime ReturnDepartureDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime ReturnReturnDate { get; set; }

        public int ReturnFlexibility { get; set; } = 0;

        public bool ReturnDirectFlights { get; set; } = false;

        [Required]
        public PassengerDetails Passengers { get; set; } = new PassengerDetails();

        [Required]
        public string SelectedClass { get; set; } = "Economy";
    }

}
