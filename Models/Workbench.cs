using Newtonsoft.Json;

namespace ITQLankaAPI.Models
{
    public class Workbench
    {
        public ReservationID ReservationID { get; set; }
    }

    public class ReservationID
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "ReservationID";
    }


}
