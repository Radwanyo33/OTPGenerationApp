using System.Threading.Tasks;

namespace OTPGenerationApp.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(String to, String subject, String body);
    }
}
