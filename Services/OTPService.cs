using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OTPGenerationApp.Models;
using System.Threading.Tasks;
using OTPGenerationApp.Data;
using System.Runtime.CompilerServices;

namespace OTPGenerationApp.Services
{
    public class OTPService : IOTPService
    {
        private readonly OTPcontext _context;
        private readonly ISMSService _smsService;
        private readonly IEmailService _emailService;
        private readonly Random _random = new Random();

        public OTPService(OTPcontext context, ISMSService smsService, IEmailService emailService)
        {
            _context = context;
            _smsService = smsService;
            _emailService = emailService;
        }
        public async Task<String>GenerateOTP(string destination, DeliveryMethod method, string? purpose = null)
        {
            await ClearExpiredOTPs();
            // Check if an OTP already exists for the destination and is not used or expired
            var otp = _random.Next(100000, 999999).ToString();
            var expiresAt = DateTime.UtcNow.AddMinutes(5);
            var Record = new OTPRecord
            {
                Destination = destination,
                DeliveryMethod = method,
                OTPCode = otp,
                GeneratedAt = DateTime.UtcNow,
                //IsUsed = false,
                ExpiresAt = expiresAt,
                Purpose = purpose
            };
            _context.OTPRecords.Add(Record);
            await _context.SaveChangesAsync();
            switch (method)
            {
                case DeliveryMethod.Email:
                    await _emailService.SendEmailAsync(destination, "Your OTP Code", $"Your OTP code is: {otp}");
                    break;
                case DeliveryMethod.SMS:
                    await _smsService.SendSMSAsync(destination, $"Your OTP code is: {otp}");
                    break;
            }

            return otp;
        }
        public async Task<bool> VerifyOTP(string destination, string otp)
        {
            // First check without clearing expired OTPs for performance
            var record = await _context.OTPRecords
                .AsNoTracking() // Improves read performance
                .FirstOrDefaultAsync(r => r.Destination == destination
                                      && r.OTPCode == otp
                                      && !r.IsUsed
                                      && r.ExpiresAt > DateTime.UtcNow);

            if (record == null)
            {
                await ClearExpiredOTPs(); // Only clear if OTP not found
                return false;
            }

            // Mark as used
            _context.OTPRecords.Attach(record);
            record.IsUsed = true;
            record.VerifiedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                // Handle concurrent verification attempts
                return false;
            }
        }

        private async Task ClearExpiredOTPs()
        {
            // More efficient batch deletion without loading entities
            var cutoff = DateTime.UtcNow;
            await _context.OTPRecords
                .Where(r => r.ExpiresAt <= cutoff || r.IsUsed)
                .ExecuteDeleteAsync(); // EF Core 7+ bulk delete
        }
    }
}
