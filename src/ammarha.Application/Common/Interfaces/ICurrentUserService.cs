using ammarha.Application.Common.Models;

namespace ammarha.Application.Common.Interfaces
{
    public interface ICurrentUserService
    {
        string? UserId { get; }
        Task<UserDto?> GetUserByIdAsync(string userId);
        Task<List<UserDto>> GetUsersByIdsAsync(IEnumerable<string> userIds);
    }
}
