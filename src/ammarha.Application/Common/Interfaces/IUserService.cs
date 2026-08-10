using ammarha.Domain.Enums;

namespace ammarha.Application.Common.Interfaces
{
    public interface IUserService
    {
        Task<bool> UpdateAccountStatusAsync(string userId, AccountStatus status);
    }
}
