using Microsoft.Extensions.Configuration;
using OTPGenerationApp.Services;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OTPGenerationApp.Services
{
    public class SMSService : ISMSService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public SMSService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task SendSMSAsync(string phoneNumber, string message)
        {
            // Remove any non-digit characters from phone number
            phoneNumber = new string(phoneNumber.Where(char.IsDigit).ToArray());

            // Ensure phone number starts with country code
            if (!phoneNumber.StartsWith("880"))
            {
                phoneNumber = "880" + phoneNumber.TrimStart('0');
            }

            // Get the configured SMS provider
            var smsProvider = _configuration["SMS:DefaultProvider"];

            try
            {
                switch (smsProvider)
                {
                    case "Banglalink":
                        await SendViaBanglalink(phoneNumber, message);
                        break;
                    case "GrameenPhone":
                        await SendViaGrameenPhone(phoneNumber, message);
                        break;
                    case "Teletalk":
                        await SendViaTeletalk(phoneNumber, message);
                        break;
                    case "Airtel":
                        await SendViaAirtel(phoneNumber, message);
                        break;
                    case "Robi":
                        await SendViaRobi(phoneNumber, message);
                        break;
                    default:
                        throw new InvalidOperationException("No valid SMS provider configured");
                }
            }
            catch (Exception ex)
            {
                // Log the error (implement your logging mechanism here)
                Console.WriteLine($"SMS sending failed: {ex.Message}");
                throw; // Re-throw to handle in calling code
            }
        }

        private async Task SendViaBanglalink(string phoneNumber, string message)
        {
            var client = _httpClientFactory.CreateClient();
            var apiKey = _configuration["SMS:Banglalink:ApiKey"];
            var senderId = _configuration["SMS:Banglalink:SenderId"];

            var request = new
            {
                api_key = apiKey,
                senderid = senderId,
                number = phoneNumber,
                message = message,
                type = "text" // or "unicode" for Bangla
            };

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://api.banglalink.net/api/v1/send-sms", content);
            response.EnsureSuccessStatusCode();
        }

        private async Task SendViaGrameenPhone(string phoneNumber, string message)
        {
            var client = _httpClientFactory.CreateClient();
            var username = _configuration["SMS:GrameenPhone:Username"];
            var password = _configuration["SMS:GrameenPhone:Password"];
            var senderId = _configuration["SMS:GrameenPhone:SenderId"];

            var authToken = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{username}:{password}"));

            var request = new
            {
                to = phoneNumber,
                from = senderId,
                text = message,
                type = "text-sms"
            };

            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authToken);
            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://gpcmp.grameenphone.com/ecmapigw/webresources/ecmapigw.v2", content);
            response.EnsureSuccessStatusCode();
        }

        private async Task SendViaTeletalk(string phoneNumber, string message)
        {
            var client = _httpClientFactory.CreateClient();
            var username = _configuration["SMS:Teletalk:Username"];
            var password = _configuration["SMS:Teletalk:Password"];
            var senderId = _configuration["SMS:Teletalk:SenderId"];

            var request = new
            {
                username = username,
                password = password,
                number = phoneNumber,
                message = message,
                type = "text", // or "unicode"
                mask = senderId
            };

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://bulksms.teletalk.com.bd/link_sms_send.php", content);
            response.EnsureSuccessStatusCode();
        }

        private async Task SendViaAirtel(string phoneNumber, string message)
        {
            var client = _httpClientFactory.CreateClient();
            var apiKey = _configuration["SMS:Airtel:ApiKey"];
            var senderId = _configuration["SMS:Airtel:SenderId"];

            var request = new
            {
                sender = senderId,
                route = "4", // Transactional route
                country = "880",
                sms = new[]
                {
                    new
                    {
                        message = message,
                        to = new[] { phoneNumber }
                    }
                }
            };

            client.DefaultRequestHeaders.Add("api-key", apiKey);
            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://api.airtel.com.bd/api/send-sms", content);
            response.EnsureSuccessStatusCode();
        }

        private async Task SendViaRobi(string phoneNumber, string message)
        {
            var client = _httpClientFactory.CreateClient();
            var apiKey = _configuration["SMS:Robi:ApiKey"];
            var senderId = _configuration["SMS:Robi:SenderId"];

            var request = new
            {
                api_key = apiKey,
                senderid = senderId,
                contacts = phoneNumber,
                msg = message,
                msg_type = "text" // or "unicode"
            };

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://api.robi.com.bd/v1/send-sms", content);
            response.EnsureSuccessStatusCode();
        }
    }
}