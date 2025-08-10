using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OTPGenerationApp.Models;
namespace OTPGenerationApp.Data
{
    public class OTPcontext : DbContext
    {
        public OTPcontext(DbContextOptions<OTPcontext> Options) : base(Options) 
        {
        }
        public DbSet<OTPRecord> OTPRecords { get; set; }
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<OTPRecord>()
        //        .HasIndex(r => new { r.Destination, r.IsUsed, r.ExpiresAt });
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OTPRecord>(entity =>
            {
                // Composite index for your verification query
                entity.HasIndex(r => new { r.Destination, r.OTPCode, r.IsUsed, r.ExpiresAt })
                      .HasDatabaseName("IX_OTPRecords_Verification");

                // Separate index for cleanup operations
                entity.HasIndex(r => new { r.IsUsed, r.ExpiresAt })
                      .HasDatabaseName("IX_OTPRecords_Cleanup");
            });
        }
    }
}
