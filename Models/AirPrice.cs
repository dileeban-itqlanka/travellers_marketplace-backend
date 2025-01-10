using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace ITQLankaAPI.Models
{
    public class AirPrice
    {

        public class EnclosureClass
        {
            public OfferQueryBuildFromCatalogProductOfferings OfferQueryBuildFromCatalogProductOfferings { get; set; }
        }
        public class OfferQueryBuildFromCatalogProductOfferings
        {
            [JsonProperty("BuildFromCatalogProductOfferingsRequest")]
            public BuildFromCatalogProductOfferingsRequest BuildFromCatalogProductOfferingsRequest { get; set; }
        }

        public class BuildFromCatalogProductOfferingsRequest
        {
            [JsonProperty("@type")]
            public string Type { get; set; } = "BuildFromCatalogProductOfferingsRequestAir";

            [JsonProperty("CatalogProductOfferingsIdentifier")]
            public CatalogProductOfferingsIdentifier CatalogProductOfferingsIdentifier { get; set; }

            [JsonProperty("CatalogProductOfferingSelection")]
            public List<CatalogProductOfferingSelection> CatalogProductOfferingSelection { get; set; }

            [JsonProperty("validateInventoryInd")]
            public bool ValidateInventoryInd { get; set; }
        }

        public class CatalogProductOfferingsIdentifier
        {
            [JsonProperty("Identifier")]
            public Identifier Identifier { get; set; }
        }

        public class CatalogProductOfferingSelection
        {
            [JsonProperty("CatalogProductOfferingIdentifier")]
            public CatalogProductOfferingIdentifier CatalogProductOfferingIdentifier { get; set; }

            [JsonProperty("ProductIdentifier")]
            public List<ProductIdentifier> ProductIdentifiers { get; set; }
        }

        public class CatalogProductOfferingIdentifier
        {
            [JsonProperty("Identifier")]
            public Identifier Identifier { get; set; }
        }

        public class ProductIdentifier
        {
            [JsonProperty("Identifier")]
            public Identifier Identifier { get; set; }
        }

        public class Identifier
        {
            [JsonProperty("value")]
            public string Value { get; set; }
        }
    }
}
