using System.Text.Json.Serialization;

namespace ITQLankaAPI.Models
{
    public class CatalogProductOfferingsQueryRequest
    {
        public CatalogProductOfferingsRequest CatalogProductOfferingsRequest { get; set; }
    }

    public class CatalogProductOfferingsRequest
    {
        [JsonPropertyName("@type")]
        public string Type { get; set; } = "CatalogProductOfferingsRequestAir";

        public int MaxNumberOfUpsellsToReturn { get; set; }
        public List<string> ContentSourceList { get; set; }
        public List<PassengerCriteria> PassengerCriteria { get; set; }
        public List<SearchCriteriaFlight> SearchCriteriaFlight { get; set; }
        public SearchModifiersAir SearchModifiersAir { get; set; }
    }

    public class PassengerCriteria
    {
        [JsonPropertyName("@type")]
        public string Type { get; set; } = "PassengerCriteria";

        public int Number { get; set; }
        public string PassengerTypeCode { get; set; }
    }

    public class SearchCriteriaFlight
    {
        [JsonPropertyName("@type")]
        public string Type { get; set; } = "SearchCriteriaFlight";

        public string DepartureDate { get; set; }
        public Location From { get; set; }
        public Location To { get; set; }
    }

    public class Location
    {
        public string Value { get; set; }
    }

    public class SearchModifiersAir
    {
        [JsonPropertyName("@type")]
        public string Type { get; set; } = "SearchModifiersAir";

        public List<CarrierPreference> CarrierPreference { get; set; }
    }

    public class CarrierPreference
    {
        [JsonPropertyName("@type")]
        public string Type { get; set; } = "CarrierPreference";

        public string PreferenceType { get; set; }
        public List<string> Carriers { get; set; }
    }
}
