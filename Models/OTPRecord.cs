using System;
using System.ComponentModel.DataAnnotations;

namespace OTPGenerationApp.Models
{
    public enum DeliveryMethod
    {
        Email,
        SMS
    }
    public class OTPRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(6)]
        public String OTPCode { get; set; } = null!;

        [Required]
        public String Destination { get; set; } = null!;

        [Required]
        public DeliveryMethod DeliveryMethod { get; set; }

        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        public DateTime? VerifiedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; } = false;
        [MaxLength(100)]
        public String? Purpose { get; set; }
    }
}
