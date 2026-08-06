using System.Text.Json.Serialization;

namespace ammarha.Application.Common.Models
{
    public class AuthResponse
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Token { get; set; }
        //public DateTime ExpiresOn { get; set; }
        public List<string> Roles { get; set; }
        public string Message { get; set; }
        public bool IsAuthenticated { get; set; }
        [JsonIgnore]
        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiration { get; set; }
    }
}
