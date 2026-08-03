using ammarha.Application.Common.Models;
using ammarha.Domain.Entities;

namespace ammarha.Application.Common.Interfaces
{
    public interface IJwtService
    {
        Task<string> GenerateAccessToken(UserTokenData user);

        string GenerateRefreshToken(out RefreshToken refreshToken);
    }
}
