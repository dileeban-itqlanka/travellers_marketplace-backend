using Newtonsoft.Json;

namespace ITQLankaAPI.Models
{

    public class CatalogProduct
    {
        [JsonProperty("CatalogProductOfferingsQueryRequest")]
        public CatalogProductOfferingsQueryRequest CatalogProductOfferingsQueryRequest { get; set; }
    }
    public class CatalogProductOfferingsQueryRequest
    {
        [JsonProperty("CatalogProductOfferingsRequest")]
        public CatalogProductOfferingsRequest CatalogProductOfferingsRequest { get; set; }
    }

    public class CatalogProductOfferingsRequest
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "CatalogProductOfferingsRequestAir";
        [JsonProperty("maxNumberOfUpsellsToReturn")]
        public int MaxNumberOfUpsellsToReturn { get; set; }

        [JsonProperty("offersPerPage")]
        public int OffersPerPage { get; set; }

        [JsonProperty("contentSourceList")]
        public List<string> ContentSourceList { get; set; }
        public List<PassengerCriteria> PassengerCriteria { get; set; }
        public List<SearchCriteriaFlight> SearchCriteriaFlight { get; set; }
        public SearchModifiersAir SearchModifiersAir { get; set; }

        [JsonProperty("CustomResponseModifiersAir")]
        public CustomResponseModifiersAir CustomResponseModifiersAir { get; set; } // Added this property
    }

    public class CustomResponseModifiersAir
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "CustomResponseModifiersAir";

        [JsonProperty("SearchRepresentation")]
        public string SearchRepresentation { get; set; } = "Journey";
    }

    public class PassengerCriteria
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "PassengerCriteria";
        [JsonProperty("number")]
        public int Number { get; set; }
        [JsonProperty("passengerTypeCode")]
        public string PassengerTypeCode { get; set; }
    }

    public class SearchCriteriaFlight
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "SearchCriteriaFlight";
        [JsonProperty("departureDate")]
        public string DepartureDate { get; set; }
        public Location From { get; set; }
        public Location To { get; set; }
    }

    public class Location
    {
        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("cityOrAirport")]
        public string CityOrAirport { get; set; } = "Airport Only"; // Default value
    }


    public class SearchModifiersAir
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "SearchModifiersAir";

        public List<CarrierPreference> CarrierPreference { get; set; }
        public List<CabinPreference> CabinPreference { get; set; }
        public List<ConnectionPreferences> ConnectionPreferences { get; set; }
    }

    public class ConnectionPreferences
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "ConnectionPreferencesAir";

        [JsonProperty("FlightType")]
        public FlightType FlightType { get; set; }
    }

    public class CarrierPreference
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "CarrierPreference";
        
        [JsonProperty("preferenceType")]
        public string PreferenceType { get; set; }
        [JsonProperty("carriers")]
        public List<string> Carriers { get; set; }
    }

    public class CabinPreference
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "CabinPreference";

        [JsonProperty("preferenceType")]
        public string PreferenceType { get; set; }

        [JsonProperty("cabins")]
        public List<string> Cabins { get; set; }
    }

    public class FlightType
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "FlightType";

        [JsonProperty("connectionType")]
        public string ConnectionType { get; set; } = "NonStopDirect";

        [JsonProperty("excludeInterlineConnectionsInd")]
        public bool ExcludeInterlineConnectionsInd { get; set; } = true;
    }
}
