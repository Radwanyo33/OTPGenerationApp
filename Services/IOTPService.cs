using System.Threading.Tasks;
using OTPGenerationApp.Models;

namespace OTPGenerationApp.Services
{
    public interface IOTPService
    {
        public Task<string> GenerateOTP(string Destination, DeliveryMethod method, string? purpose = null)
        {
            throw new NotImplementedException();
        }

        public Task<bool> VerifyOTP(string Destination, string otp)
        {
            throw new NotImplementedException();
        }
    }
}
