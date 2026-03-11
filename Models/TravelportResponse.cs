using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text.Json.Serialization;

namespace ITQLankaAPI.Models
{

    public class CatalogProductOfferingsResponseWrapper
    {
        [JsonProperty("CatalogProductOfferingsResponse")]
        public CatalogProductOfferingsResponse Response { get; set; }
    }

    public class CatalogProductOfferingsResponse
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "CatalogProductOfferingsResponse";
        public string TransactionId { get; set; }
        public CatalogProductOfferings CatalogProductOfferings { get; set; }
        public Result Result { get; set; }
        public List<ReferenceItem> ReferenceList { get; set; }
    }

    public class Result
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "Result";
    }

    public class ReferenceItem
    {
        public List<FlightDetail> Flight { get; set; }
        public List<Product> Product { get; set; }
        public List<TermsAndConditions> TermsAndConditions { get; set; }
        public List<Brand> Brand { get; set; }
    }


    public class FlightDetail
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "FlightDetail";
        public int Distance { get; set; }
        public string Duration { get; set; }
        public string Carrier { get; set; }
        public string Number { get; set; }
        public string Equipment { get; set; }
        public string Id { get; set; }
        public DepartureDetail Departure { get; set; }
        public ArrivalDetail Arrival { get; set; }
        public string Terminal { get; set; }
        public string AvailabilitySourceCode { get; set; }
        public string OperatingCarrierName { get; set; }
        public List<IntermediateStop> IntermediateStop { get; set; }
    }


    public class IntermediateStop
    {
        public string ArrivalFlightDuration { get; set; }
        public string DepartureFlightDuration { get; set; }
        public string Duration { get; set; }
        public DateTime ArrivalDate { get; set; }
        public DateTime DepartureDate { get; set; }
        public string ArrivalTime { get; set; }
        public string DepartureTime { get; set; }
        public string Value { get; set; }
    }

    public class DepartureDetail
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "DepartureDetail";
        public string Location { get; set; }
        public DateTime Date { get; set; }  // Changed to DateTime for proper handling
        public string Time { get; set; }
    }

    public class ArrivalDetail
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "ArrivalDetail";
        public string Location { get; set; }
        public DateTime Date { get; set; }  // Changed to DateTime for proper handling
        public string Time { get; set; }
    }


    public class Product
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "ProductAir";
        public string TotalDuration { get; set; }
        public string Id { get; set; }
        public int Quantity { get; set; }
        public List<FlightSegment> FlightSegment { get; set; }
        public List<PassengerFlight> PassengerFlight { get; set; }
    }

    public class FlightSegment
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "FlightSegment";
        public int Sequence { get; set; }
        public Flight Flight { get; set; }
    }

    public class Flight
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "Flight";

        public string FlightRef { get; set; }
        public string Duration { get; set; }
        public string Carrier { get; set; }
        public string Number { get; set; }
        public string Equipment { get; set; }
        public string Id { get; set; }
        public DepartureDetail Departure { get; set; }
        public ArrivalDetail Arrival { get; set; }
    }


    public class PassengerFlight
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "PassengerFlight";
        public int PassengerQuantity { get; set; }
        public string PassengerTypeCode { get; set; }
        public List<FlightProduct> FlightProduct { get; set; }
    }

    public class FlightProduct
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "FlightProduct";
        public List<int> SegmentSequence { get; set; }
        public string ClassOfService { get; set; }
        public string Cabin { get; set; }
        public string FareBasisCode { get; set; }
        public string FareType { get; set; }
        public string FareTypeCode { get; set; }

    }

  

    public class TermsAndConditions
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "ReferenceListTermsAndConditions";
        public string Id { get; set; }
        public List<BaggageAllowanceDetail> BaggageAllowance { get; set; }
        public List<ValidatingAirline> ValidatingAirline { get; set; }
        public List<TicketingAgency> TicketingAgency { get; set; }
        public DateTime PaymentTimeLimit { get; set; }  // Changed to DateTime
        public List<Penalty> Penalties { get; set; }
    }

    public class BaggageAllowanceDetail
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "BaggageAllowanceDetail";
        public string BaggageType { get; set; }
        public string ValidatingAirlineCode { get; set; }
        public List<string> ProductRef { get; set; }
        public List<BaggageItem> BaggageItem { get; set; }
        public List<int> SegmentSequenceList { get; set; }
        public List<string> PassengerTypeCodes { get; set; }
        public string Url { get; set; }
    }

    public class BaggageItem
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "BaggageItem";
        public List<Measurement> Measurement { get; set; }
        public string Text { get; set; }
    }

    public class Measurement
    {
        public string MeasurementType { get; set; }
        public string Unit { get; set; }
        public int Value { get; set; }
    }

    public class ValidatingAirline
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "ValidatingAirline";
        public string ValidatingAirlines { get; set; }
    }

    public class TicketingAgency
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "TicketingAgency";
        public string Code { get; set; }
        public List<string> ProductRef { get; set; }
    }

    public class Penalty
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "Penalties";
        public List<ChangePermitted> Change { get; set; }
        public List<CancelPermitted> Cancel { get; set; }
        public List<string> PassengerTypeCodes { get; set; }
    }

    public class ChangePermitted
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "ChangePermitted";
        public List<string> PenaltyTypes { get; set; }
        public string PenaltyAppliesTo { get; set; }
        public List<PenaltyAmount> Penalty { get; set; }
    }

    public class CancelPermitted
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "CancelPermitted";
        public List<string> PenaltyTypes { get; set; }
        public string PenaltyAppliesTo { get; set; }
        public List<PenaltyAmount> Penalty { get; set; }
    }

    public class PenaltyAmount
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "PenaltyAmount";
        public CurrencyAmount Amount { get; set; }
    }

    public class CurrencyAmount
    {
        public string Code { get; set; }
        public int MinorUnit { get; set; }
        public decimal Value { get; set; }  // Changed to decimal
    }

  

    public class Brand
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "ReferenceListBrand";
        public string Name { get; set; }
        public int Tier { get; set; }
        public List<int> ShelfNumbers { get; set; }
        public string Code { get; set; }
        public string Id { get; set; }
        public Identifier Identifier { get; set; }
        public List<BrandAttribute> BrandAttribute { get; set; }
        public List<string> ImageURL { get; set; }
    }

    public class Identifier
    {
        public string Value { get; set; }
    }

    public class BrandAttribute
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "BrandAttribute";
        public string Classification { get; set; }
        public string Inclusion { get; set; }
        public string GroupCode { get; set; }
        public string SubGroupCode { get; set; }
    }

    public class CatalogProductOfferings
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "CatalogProductOfferings";
        public Identifier Identifier { get; set; }
        public List<CatalogProductOffering> CatalogProductOffering { get; set; }
    }

    public class CatalogProductOffering
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "CatalogProductOffering";
        public int Sequence { get; set; }
        public string Id { get; set; }
        public string Departure { get; set; }
        public string Arrival { get; set; }
        public List<BrandID> Brand { get; set; }
        public List<ProductBrandOptions> ProductBrandOptions { get; set; }
    }

    public class BrandID
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "BrandID";
        public string BrandRef { get; set; }
    }

    public class ProductBrandOptions
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "ProductBrandOptions";
        public List<string> FlightRefs { get; set; }
        public List<FlightDetail> FlightRefsDetails { get; set; } = new List<FlightDetail>();
        public List<ProductBrandOffering> ProductBrandOffering { get; set; }
    }

    public class ProductBrandOffering
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "ProductBrandOffering";
        public Price Price { get; set; }
        public BrandID Brand { get; set; }
        public List<Brand> BrandDetail { get; set; } = new List<Brand>();
        public List<ProductID> Product { get; set; }
        public List<Product> ProductDetail { get; set; } = new List<Product>();
        public TermsAndConditionsID TermsAndConditions { get; set; }
        public List<TermsAndConditions> TermsAndConditionDetail { get; set; } = new List<TermsAndConditions>();
        public List<string> CombinabilityCode { get; set; }
        public BestCombinablePriceDetail BestCombinablePrice { get; set; }
        public string ContentSource { get; set; }
    }

    public class Price
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "PriceDetail";
        public CurrencyCode CurrencyCode { get; set; }
        public decimal Base { get; set; }
        public decimal TotalTaxes { get; set; }
        public decimal TotalFees { get; set; }
        public decimal TotalPrice { get; set; }
        public List<PriceBreakdownAir> PriceBreakdown { get; set; }
    }

    public class ProductID
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "ProductID";
        public string ProductRef { get; set; }
    }

    public class TermsAndConditionsID
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "TermsAndConditionsID";
        public string TermsAndConditionsRef { get; set; }
    }

    public class BestCombinablePriceDetail
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "BestCombinablePriceDetail";
        public CurrencyCode CurrencyCode { get; set; }
        public decimal Base { get; set; }
        public decimal TotalTaxes { get; set; }
        public decimal TotalFees { get; set; }
        public decimal TotalPrice { get; set; }
        public List<PriceBreakdownAir> PriceBreakdown { get; set; }
    }

    public class CurrencyCode
    {
        public int DecimalPlace { get; set; }
        public string Value { get; set; }
    }

    public class PriceBreakdownAir
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "PriceBreakdownAir";
        public int Quantity { get; set; }
        public string RequestedPassengerType { get; set; }
        public Amount Amount { get; set; }
    }

    public class Amount
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "Amount";
        public CurrencyCode CurrencyCode { get; set; }
        public decimal Base { get; set; }
        public TaxesDetail Taxes { get; set; }
        public FeesDetail Fees { get; set; }
        public decimal Total { get; set; }
    }

    public class TaxesDetail
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "TaxesDetail";
        public decimal TotalTaxes { get; set; }
        public List<Tax> Tax { get; set; }
    }

    public class Tax
    {
        public string TaxCode { get; set; }
        public decimal Value { get; set; }
    }

    public class FeesDetail
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "FeesDetail";
        public decimal TotalFees { get; set; }
    }
}
