using ammarha.Domain.Enums;

namespace ammarha.Application.Common.Interfaces
{
    public interface IUserService
    {
        Task<bool> UpdateAccountStatusAsync(string userId, AccountStatus status);
        Task<Dictionary<string, string>> GetFullNamesAsync(IEnumerable<string> userIds);
        Task<bool> UpdateProfilePictureAsync(string userId, string url);
        Task<bool> UpdateProfileAsync(string userId, string? fullName, string? phoneNumber, string? location);
    }
}
