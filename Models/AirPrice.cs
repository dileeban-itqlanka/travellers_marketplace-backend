using Newtonsoft.Json;
using System;
using System.Collections.Generic;
namespace ITQLankaAPI.Models
{
    public class AirPrice
    {

        public class EnclosureClass
        {
            public OfferQueryBuildFromProducts OfferQueryBuildFromProducts { get; set; }
        }
        public class OfferQueryBuildFromProducts
        {
            [JsonProperty("BuildFromProductsRequest")]
            public BuildFromProductsRequestAir BuildFromProductsRequest { get; set; }
        }

        public class BuildFromProductsRequestAir
        {
            [JsonProperty("@type")]
            public string Type { get; set; } = "BuildFromProductsRequestAir";

            [JsonProperty("PassengerCriteria")]
            public List<PassengerCriteria> PassengerCriteria { get; set; }

            [JsonProperty("ProductCriteriaAir")]
            public List<ProductCriteriaAir> ProductCriteriaAir { get; set; }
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

        public class ProductCriteriaAir
        {
            [JsonProperty("SpecificFlightCriteria")]
            public List<SpecificFlightCriteria> SpecificFlightCriteria { get; set; }

            [JsonProperty("sequence")]
            public int Sequence { get; set; }
        }

        public class SpecificFlightCriteria
        {
            [JsonProperty("flightNumber")]
            public string FlightNumber { get; set; }

            [JsonProperty("carrier")]
            public string Carrier { get; set; }

            [JsonProperty("departureDate")]
            public string DepartureDate { get; set; }

            [JsonProperty("departureTime")]
            public string DepartureTime { get; set; }

            [JsonProperty("arrivalDate")]
            public string ArrivalDate { get; set; }

            [JsonProperty("arrivalTime")]
            public string ArrivalTime { get; set; }

            [JsonProperty("from")]
            public string From { get; set; }

            [JsonProperty("to")]
            public string To { get; set; }

            [JsonProperty("classOfService")]
            public string ClassOfService { get; set; }

            [JsonProperty("cabin")]
            public string Cabin { get; set; }

            [JsonProperty("segmentSequence")]
            public int SegmentSequence { get; set; }

            [JsonProperty("brandTier")]
            public string BrandTier { get; set; }

            [JsonProperty("AvailabilitySourceCode")]
            public string AvailabilitySourceCode { get; set; }

            [JsonProperty("ContentSource")]
            public string ContentSource { get; set; }
        }
    }
}
