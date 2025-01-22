using Newtonsoft.Json;

namespace ITQLankaAPI.Models
{
    public class PriceReq
    {
        [JsonProperty("identifier")]
        public string Identifier { get; set; }

        [JsonProperty("departureId")]
        public string DepartureId { get; set; }

        [JsonProperty("departurePid")]
        public string DeparturePid { get; set; }

        [JsonProperty("returnId", NullValueHandling = NullValueHandling.Ignore)]
        public string? ReturnId { get; set; }

        [JsonProperty("returnPid", NullValueHandling = NullValueHandling.Ignore)]
        public string? ReturnPid { get; set; }
    }
}

