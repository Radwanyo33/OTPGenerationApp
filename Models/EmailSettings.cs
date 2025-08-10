namespace OTPGenerationApp.Models
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; } = null!;
        public int SmtpPort { get; set; }
        public string SmtpUsername { get; set; } = null!;
        public string SmtpPassword { get; set; } = null!;
        public bool EnableSsl { get; set; }

        public string FromName { get; set; } = "OTP Generation App"; // Default name, can be overridden
    }
}
