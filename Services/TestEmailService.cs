using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace OTPGenerationApp.Services
{
    public class TestEmailService : IEmailService
    {
        private readonly ILogger<TestEmailService> _logger;

        public TestEmailService(ILogger<TestEmailService> logger)
        {
            _logger = logger;
        }

        public Task SendEmailAsync(string to, string subject, string body)
        {
            // Simulate email sending (logs to console instead)
            _logger.LogInformation($"\n📧 [TEST EMAIL] To: {to}\nSubject: {subject}\nBody: {body}\n");
            return Task.CompletedTask;
        }
    }
}