namespace ITQLankaAPI.Models
{
    public class ApiCredentials
    {
        public int Id { get; set; }  // Primary key
        public string PCC { get; set; }
        public string ClientId { get; set; }
        public byte[] ClientSecret { get; set; } // Encrypted, so decrypt when using
        public string Username { get; set; }
        public byte[] Password { get; set; } // Encrypted, so decrypt when using
        public string XauthTravelportAccessgroup { get; set; }
    }

    public class AuthorizeRequest
    {
        public string PCC { get; set; }
    }

    public class SmtpSettings
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
