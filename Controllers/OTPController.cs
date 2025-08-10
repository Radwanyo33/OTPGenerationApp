using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OTPGenerationApp.Models;
using OTPGenerationApp.Services;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace OTPGenerationApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OTPController : ControllerBase
    {
        private readonly IOTPService _otpService;

        public OTPController(IOTPService otpService)
        {
            _otpService = otpService;
        }
        [HttpPost("generate")]
        public async Task<IActionResult> GenerateOTP([FromBody] OTPRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var otp = await _otpService.GenerateOTP(request.Destination, request.Method, request.Purpose);
            return Ok(new { Message = "OTP generated and sent successfully" });
        }
        [HttpPost("verify")]
        public async Task<IActionResult> VerifyOTP([FromBody] OTPVerificationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var isValid = await _otpService.VerifyOTP(request.Destination, request.OTP);
            return isValid 
                ? Ok(new { Message = "OTP verified successfully" }) 
                : BadRequest(new { Message = "Invalid or expired OTP" });
        }
        public class OTPRequest
        {
            public string Destination { get; set; } = null!;
            public DeliveryMethod Method { get; set; }
            public string? Purpose { get; set; }
        }

        public class OTPVerificationRequest
        {
            [Required(ErrorMessage = "Destination (email/phone) is required")]
            public string Destination { get; set; } = null!;

            [Required(ErrorMessage = "OTP code is required")]
            [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be 6 digits")]
            public string OTP { get; set; } = null!;
        }
    }
}
