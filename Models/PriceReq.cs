namespace ITQLankaAPI.Models
{
    public class PriceReq
    {
        public class FlightProduct
        {
            public string ClassOfService { get; set; }
            public string Cabin { get; set; }
            public int SegmentSequence { get; set; }
        }

        public class PassengerCriteria
        {
            public int Number { get; set; }
            public string PassengerTypeCode { get; set; }
        }

        public class FlightRequestPrice
        {
            public FlightProduct FlightProduct { get; set; }
            public List<PassengerCriteria> PassengerCriteria { get; set; }
        }

    }
}
