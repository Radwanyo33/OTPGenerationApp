using System.Threading.Tasks;
namespace OTPGenerationApp.Services
{
    public interface ISMSService
    {
        Task SendSMSAsync(String phoneNumber, String message);
    }
}
