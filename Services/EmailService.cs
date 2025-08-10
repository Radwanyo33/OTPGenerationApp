using Microsoft.Extensions.Options;
using OTPGenerationApp.Models;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace OTPGenerationApp.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
        {
            _settings = emailSettings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                using var client = new SmtpClient()
                {
                    Host = _settings.SmtpServer,
                    Port = _settings.SmtpPort,
                    EnableSsl = true, // Force SSL/TLS
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(_settings.SmtpUsername, _settings.SmtpPassword),
                    Timeout = 30000
                };

                // Explicit TLS configuration
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
                //ServicePointManager.ServerCertificateValidationCallback = (s, cert, chain, errors) => true;

                var message = new MailMessage
                {
                    From = new MailAddress(_settings.SmtpUsername, _settings.FromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                message.To.Add(to);

                await client.SendMailAsync(message);
            }
            catch (SmtpException ex)
            {
                throw new Exception($"Failed to send email. Ensure: " +
                    $"\n1. SSL is enabled (port 587)" +
                    $"\n2. Correct app password is used" +
                    $"\n3. Gmail account allows less secure apps", ex);
            }
        }
    }
}