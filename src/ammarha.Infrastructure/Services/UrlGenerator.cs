using ammarha.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace ammarha.Infrastructure.Services
{
    public class UrlGenerator : IUrlGenerator
    {
        private readonly IConfiguration _configuration;
        public UrlGenerator(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string GenerateEmailConfirmationLink(string userId, string token)
        {
            var baseUrl = _configuration["Local:BaseUrl"];
            //var baseUrl = _configuration["ngrok:BaseUrl"];
            //var baseUrl = _configuration["Monster:BaseUrl"];
            //var baseUrl = _configuration["Frontend:BaseUrl"];

            return $"{baseUrl}/api/Authentication/confirm-email?userId={userId}&token={Uri.EscapeDataString(token)}";
        }

        public string GeneratePasswordResetLink(string userId, string token)
        {
            var baseUrl = _configuration["Local:BaseUrl"];
            //var baseUrl = _configuration["ngrok:BaseUrl"];
            //var baseUrl = _configuration["Monster:BaseUrl"];
            //var baseUrl = _configuration["Frontend:BaseUrl"];

            return $"{baseUrl}/api/Authentication/reset-password?userId={userId}&token={Uri.EscapeDataString(token)}";
        }
    }
}
