using ammarha.Application.Common.Interfaces;
using ammarha.Domain.Enums;
using ammarha.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ammarha.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<bool> UpdateAccountStatusAsync(string userId, AccountStatus status)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return false;

            user.AccountStatus = status;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<Dictionary<string, string>> GetFullNamesAsync(IEnumerable<string> userIds)
        {
            var ids = userIds
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct()
                .ToList();

            var users = await _userManager.Users
                .Where(x => ids.Contains(x.Id))
                .Select(x => new
                {
                    x.Id,
                    x.FullName
                })
                .ToListAsync();

            return users.ToDictionary(
                x => x.Id,
                x => x.FullName);
        }

        public async Task<bool> UpdateProfilePictureAsync(string userId, string url)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                return false;
            }

            user.ProfilePictureUrl = url;
            user.UpdatedAt = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> UpdateProfileAsync(string userId, string? fullName, string? phoneNumber, string? location)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return false;

            if (fullName is not null)
                user.FullName = fullName;

            if (phoneNumber is not null)
                user.PhoneNumber = phoneNumber;

            if (location is not null)
                user.Location = location;

            user.UpdatedAt = DateTime.UtcNow;

            return true;
        }
    }
}
