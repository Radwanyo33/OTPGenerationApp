using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace OTPGenerationApp.Data
{
    public class OTPContextFactory : IDesignTimeDbContextFactory<OTPcontext>
    {
        public OTPcontext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var builder = new DbContextOptionsBuilder<OTPcontext>();
            var connectionString = configuration.GetConnectionString("OTPDatabase");

            builder.UseSqlServer(connectionString);

            return new OTPcontext(builder.Options);
        }
    }
}