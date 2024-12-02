using Newtonsoft.Json;
using System.Collections.Generic;

namespace ITQLankaAPI.Models
{
    public class CatalogProductOfferingsResponse
    {
        public string TransactionId { get; set; }
        public List<FlightOffer> FlightOffers { get; set; }
    }

    public class FlightOffer
    {
        public int Sequence { get; set; }
        public string Departure { get; set; }
        public string Arrival { get; set; }
        public List<string> BrandReferences { get; set; }
        public List<ProductBrandOption> ProductBrandOptions { get; set; }
    }

    public class ProductBrandOption
    {
        public List<string> FlightRefs { get; set; }
        public List<ProductBrandOffering> ProductBrandOfferings { get; set; }
    }

    public class ProductBrandOffering
    {
        public string BrandRef { get; set; }
        public PriceDetails Price { get; set; }
        public List<PriceBreakdown> PriceBreakdowns { get; set; }
        public List<TaxDetail> Taxes { get; set; }
        public string TermsAndConditionsRef { get; set; }
        public string TermsAndConditionsText { get; set; }
        public List<FlightDetail> Flights { get; set; }

        public List<FareOption> FareOptions { get; set; } // New property
    }

    public class PriceDetails
    {
        public string Currency { get; set; }
        public decimal Base { get; set; }
        public decimal TotalTaxes { get; set; }
        public decimal TotalFees { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class PriceBreakdown
    {
        public string PassengerType { get; set; }
        public decimal Base { get; set; }
        public decimal Taxes { get; set; }
        public decimal Total { get; set; }
    }

    public class TaxDetail
    {
        public string TaxCode { get; set; }
        public decimal Value { get; set; }
    }

    public class FlightDetail
    {
        public string FlightRef { get; set; }
        public string Departure { get; set; }
        public string Arrival { get; set; }
    }

    public class BaggageDetail
    {
        public string Allowance { get; set; }
    }

    public class FareOption
    {
        public string FareCode { get; set; }
        public string Description { get; set; }
        public PriceDetails Price { get; set; }
    }


}


