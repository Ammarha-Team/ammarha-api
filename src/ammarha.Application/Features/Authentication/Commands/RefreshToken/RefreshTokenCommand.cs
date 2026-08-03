using ammarha.Application.Common.Models;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.RefreshToken
{
    public record RefreshTokenCommand(string refreshToken) : IRequest<Result<AuthResponse>>;
}
