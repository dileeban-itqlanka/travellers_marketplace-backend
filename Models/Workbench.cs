using Newtonsoft.Json;

namespace ITQLankaAPI.Models
{
    public class Workbench
    {
        public ReservationID ReservationID { get; set; }
    }

    public class ReservationID
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "ReservationID";
    }

    public class PaymentRequestModel
    {
        public string Identifier { get; set; } // ReservationWorkbench ID
        public string PaymentIdentifier { get; set; }
        public string FormOfPaymentIdentifier { get; set; }
        public string OfferIdentifier { get; set; }
        public string Amount { get; set; }
    }



}
