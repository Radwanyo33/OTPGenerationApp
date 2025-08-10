using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using OTPGenerationApp.Data;
using OTPGenerationApp.Filters;
using OTPGenerationApp.Models;
using OTPGenerationApp.Services;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddHttpClient();
builder.Services.AddControllers();

// Configure JSON serialization (critical fix)
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.TypeInfoResolver = new DefaultJsonTypeInfoResolver();
});

builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
{
    options.JsonSerializerOptions.TypeInfoResolver = new DefaultJsonTypeInfoResolver();
});

// Configure EmailSettings
//builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddTransient<IEmailService, TestEmailService>();
//builder.Services.AddTransient<IEmailService, MailKitEmailService>();
// Register EmailService with IOptions<EmailSettings>
//builder.Services.AddSingleton<IEmailService, EmailService>();
//builder.Services.AddScoped<IEmailService, EmailService>(); // Better for DI scope
//builder.Services.AddLogging();



//builder.Services.AddSingleton<IEmailService>(provider =>
//{
//    var settings = provider.GetRequiredService<IOptions<EmailSettings>>().Value;
//    return new EmailService(
//        settings.SmtpServer,
//        settings.SmtpPort,
//        settings.SmtpUsername,
//        settings.SmtpPassword,
//        settings.EnableSsl,
//        settings.FromName
//    );
//});

// Register other services
builder.Services.AddSingleton<ISMSService, SMSService>();
builder.Services.AddScoped<IOTPService, OTPService>();

// Add DbContext
builder.Services.AddDbContext<OTPcontext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OTPDatabase")));

// Add Swagger/OpenAPI (simplified configuration)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1" });
    c.UseInlineDefinitionsForEnums();
});



var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Use default UI configuration
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/test-email", async (IEmailService emailService) =>
{
    try
    {
        await emailService.SendEmailAsync(
            "your-other-email@test.com",
            "Gmail Test",
            "Testing SMTP connection");
        return "Success! Check your inbox.";
    }
    catch (Exception ex)
    {
        return $"Failed: {ex.Message}";
    }
});

// Apply migrations
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<OTPcontext>();
    dbContext.Database.Migrate();
}

app.Run();