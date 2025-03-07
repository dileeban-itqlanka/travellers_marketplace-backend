namespace ITQLankaAPI.Models
{

    public class FlightOffering {
        [JsonProperty("@type")]
        public string Type { get; set; }
    public int Sequence { get; set; }
    public string Id { get; set; }
    public string Departure { get; set; }
    public string Arrival { get; set; }
    public List < ProductBrandOption > ProductBrandOptions { get; set; }
}

public class ProductBrandOption {
        [JsonProperty("@type")]
    public string Type { get; set; }
    public List<string> FlightRefs { get; set; }
    public List<FlightDetail> FlightRefsDetails { get; set; }  // Change this to hold FlightDetail objects
    public List < ProductBrandOffering > ProductBrandOffering { get; set; }
}

public class FlightDetail {
    [JsonProperty("@type")]
    public string Type { get; set; }
    public int Distance { get; set; }
    public string Id { get; set; }
    public DepartureDetail Departure { get; set; }
    public ArrivalDetail Arrival { get; set; }
}

public class DepartureDetail {
    public string Location { get; set; }
    public string Date { get; set; }
    public string Time { get; set; }
}

public class ArrivalDetail {
    public string Location { get; set; }
    public string Terminal { get; set; }
    public string Date { get; set; }
    public string Time { get; set; }
}

public class ProductBrandOffering {
        [JsonProperty("@type")]
        public string Type { get; set; }
    public List < Product > Product { get; set; }
    public TermsAndConditions TermsAndConditions { get; set; }
}

public class Product {
        [JsonProperty("@type")]
        public string Type { get; set; }
    public ProductRef ProductRef { get; set; }
}

public class ProductRef {
        [JsonProperty("@type")]
        public string Type { get; set; }
    public string Id { get; set; }
    public List < FlightSegment > FlightSegment { get; set; }
    public List < PassengerFlight > PassengerFlight { get; set; }
}

public class FlightSegment {
        [JsonProperty("@type")]
        public string Type { get; set; }
    public Flight Flight { get; set; }
}

public class Flight {
    public string FlightRef { get; set; }
}

public class PassengerFlight {
        [JsonProperty("@type")]
        public string Type { get; set; }
    public int PassengerQuantity { get; set; }
    public string PassengerTypeCode { get; set; }
    public List < FlightProduct > FlightProduct { get; set; }
}

public class FlightProduct {
        [JsonProperty("@type")]
        public string Type { get; set; }
    public List < int > SegmentSequence { get; set; }
    public string ClassOfService { get; set; }
    public string Cabin { get; set; }
}

public class TermsAndConditions {
        [JsonProperty("@type")]
        public string Type { get; set; }
    public TermsAndConditionsRef TermsAndConditionsRef { get; set; }
}

public class TermsAndConditionsRef {
    public string Type { get; set; }
    public string Id { get; set; }
    public List < BaggageAllowanceDetail > BaggageAllowance { get; set; }
    public List < ValidatingAirline > ValidatingAirline { get; set; }
    public List < TicketingAgency > TicketingAgency { get; set; }
}

public class BaggageAllowanceDetail {
    public string Type { get; set; }
    public string BaggageType { get; set; }
    public string ValidatingAirlineCode { get; set; }
    public List < string > ProductRef { get; set; }
    public List < BaggageItem > BaggageItem { get; set; }
}

public class BaggageItem {
        [JsonProperty("@type")]
        public string Type { get; set; }
    public List < Measurement > Measurement { get; set; }
    public string Text { get; set; }
}

public class Measurement {
    public string MeasurementType { get; set; }
    public string Unit { get; set; }
    public int Value { get; set; }
}

public class ValidatingAirline {
        [JsonProperty("@type")]
        public string Type { get; set; }
    public string ValidatingAirline { get; set; }
}

public class TicketingAgency {
        [JsonProperty("@type")]
        public string Type { get; set; }
    public string Code { get; set; }
    public List < string > ProductRef { get; set; }
}
}
