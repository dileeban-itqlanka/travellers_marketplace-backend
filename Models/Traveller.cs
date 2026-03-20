using Newtonsoft.Json;

namespace ITQLankaAPI.Models
{
    public class TravelerRequest
    {
        [JsonProperty("travelers")]  // Ensure correct JSON mapping
        public Traveller[] Travelers { get; set; }
    }

    public class Traveller
    {   
        public string Prefix { get; set; }
        public string PassengerTypeCode { get; set; }
        public string Given { get; set; }
        public string Surname { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string IssueCountry { get; set; }
        public string CountryAccessCode { get; set; }
        public string DocNumber { get; set; }
        public string DocType { get; set; }
        public string Role { get; set; }
        public DateTime ExpireDate { get; set; }
        public DateTime MinDate { get; set; }
        public DateTime MaxDate { get; set; }
    }

    // Wrapper class for handling an array of travelers
    public class ExternalTraveler
    {
        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("passengerTypeCode")]
        public string PassengerTypeCode { get; set; }

        [JsonProperty("PersonName")]
        public PersonNameDetail PersonName { get; set; }

        [JsonProperty("Telephone")]
        public List<TelephoneDetail> Telephone { get; set; }

        [JsonProperty("Email")]
        public List<EmailDetail> Email { get; set; }

        [JsonProperty("TravelDocument")]
        public List<TravelDocumentDetail> TravelDocument { get; set; }
    }

    public class PersonNameDetail
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "PersonNameDetail";

        [JsonProperty("Prefix")]
        public string Prefix { get; set; }

        [JsonProperty("Given")]
        public string Given { get; set; }

        [JsonProperty("Surname")]
        public string Surname { get; set; }
    }  
    public class PersonName
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "PersonName";

        [JsonProperty("Prefix")]
        public string Prefix { get; set; }

        [JsonProperty("Given")]
        public string Given { get; set; }

        [JsonProperty("Surname")]
        public string Surname { get; set; }
    }

    public class TelephoneDetail
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "Telephone";

        [JsonProperty("countryAccessCode")]
        public string CountryAccessCode { get; set; }

        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("role")]
        public string Role { get; set; } 
    }

    public class EmailDetail
    {
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class TravelDocumentDetail
    {
        [JsonProperty("@type")]
        public string Type { get; set; } = "TravelDocumentDetail";

        [JsonProperty("docNumber")]
        public string DocNumber { get; set; }

        [JsonProperty("docType")]
        public string DocType { get; set; }

        [JsonProperty("expireDate")]
        public string ExpireDate { get; set; }

        [JsonProperty("issueCountry")]
        public string IssueCountry { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("Gender")]
        public string Gender { get; set; }

        [JsonProperty("PersonName")]
        public PersonName PersonName { get; set; }
    }

    public class ExternalTravelerRequest
    {
        [JsonProperty("Traveler")]
        public ExternalTraveler Traveler { get; set; }
    }
}
