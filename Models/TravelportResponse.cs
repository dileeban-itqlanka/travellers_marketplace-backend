using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace ITQLankaAPI.Models
{

    public class SearchResponse
    {
        public string TransactionId { get; set; }
        public CatalogProductOfferingsResponse CatalogProductOfferingsResponse { get; set; }
        public Result Result { get; set; }
        public List<ReferenceListItem> ReferenceList { get; set; }
    }

    public class CatalogData
    {
        public string Identifier { get; set; }
        public List<CatalogProductOffering> CatalogProductOfferings { get; set; }
        public List<ReferenceListItem> ReferenceList { get; set; }
    }

    public class Result
    {
        public string Status { get; set; }
    }
    public class CatalogProductOfferingsResponse
    {
        public string TransactionId { get; set; }
        public string Identifier { get; set; }
        public List<CatalogProductOffering> CatalogProductOffering { get; set; }
        public List<ReferenceListItem> ReferenceList { get; set; }
    }

    public class CatalogProductOffering
    {
        public int Sequence { get; set; }
        public string Id { get; set; }
        public string Departure { get; set; }
        public string Arrival { get; set; }
        public List<Brand> Brand { get; set; }
        public List<ProductBrandOption> ProductBrandOptions { get; set; }
    }

    public class ProductBrandOption
    {
        public List<string> FlightRefs { get; set; }
        public List<ProductBrandOffering> ProductBrandOffering { get; set; }
    }

    public class ProductBrandOffering
    {
        public Price Price { get; set; }
        public Brand Brand { get; set; }
        public List<Product> Product { get; set; }
        public TermsAndConditions TermsAndConditions { get; set; }
    }

    public class Price
    {
        public string CurrencyCode { get; set; }
        public decimal Base { get; set; }
        public decimal TotalTaxes { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class Brand
    {
        public string Name { get; set; }
        public string BrandRef { get; set; }
    }

    public class Product
    {
        public string ProductRef { get; set; }
    }

    public class TermsAndConditions
    {
        public string TermsAndConditionsRef { get; set; }
    }

    public class ReferenceListItem
    {
        public string Type { get; set; }
        public List<Flight> Flight { get; set; }
    }

    public class Flight
    {
        public string Id { get; set; }
        public string Departure { get; set; }
        public string Arrival { get; set; }
    }

}
