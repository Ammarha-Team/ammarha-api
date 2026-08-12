using ammarha.Domain.Entities;
using ammarha.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace ammarha.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public UserRole Role { get; set; }

        public List<RefreshToken> RefreshTokens { get; set; } = new();

        public DateTime? LastLogin { get; set; }
        public int EmailConfirmationRetryCount { get; set; } = 0;
        public DateTime? LastEmailSentOn { get; set; }

        public string? Location { get; set; }
        public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
