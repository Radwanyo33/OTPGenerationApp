using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using OTPGenerationApp.Models;
using System;
using System.Threading.Tasks;

namespace OTPGenerationApp.Services
{
    public class MailKitEmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<MailKitEmailService> _logger;

        public MailKitEmailService(
            IOptions<EmailSettings> settings,
            ILogger<MailKitEmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            using var client = new SmtpClient();
            await client.ConnectAsync(
                _settings.SmtpServer,
                _settings.SmtpPort,
                SecureSocketOptions.StartTls); // ← Modern TLS handling

            await client.AuthenticateAsync(_settings.SmtpUsername, _settings.SmtpPassword);


            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.FromName, _settings.SmtpUsername));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = body };

            /*using var client = new SmtpClient();*/

            try
            {
                await client.ConnectAsync(
                    _settings.SmtpServer,
                    _settings.SmtpPort,
                    SecureSocketOptions.StartTls);

                await client.AuthenticateAsync(
                    _settings.SmtpUsername,
                    _settings.SmtpPassword);

                await client.SendAsync(message);
                _logger.LogInformation($"Email sent to {to}");
            }
            catch (AuthenticationException ex)
            {
                _logger.LogError(ex, "Gmail authentication failed");
                throw new Exception("Invalid email credentials. Verify your Gmail app password.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send email to {to}");
                throw;
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }
    }
}