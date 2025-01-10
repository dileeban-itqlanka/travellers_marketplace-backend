using Newtonsoft.Json;

namespace ITQLankaAPI.Models
{
    public class PriceReq
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("identifier")]
        public string Identifier { get; set; }

        [JsonProperty("pid")]
        public string Pid { get; set; }
    }
}
