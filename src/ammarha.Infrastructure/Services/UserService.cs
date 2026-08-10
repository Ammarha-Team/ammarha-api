using ammarha.Application.Common.Interfaces;
using ammarha.Domain.Enums;
using ammarha.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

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
    }
}
