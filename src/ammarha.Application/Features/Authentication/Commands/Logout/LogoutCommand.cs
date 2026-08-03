using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.Logout
{
    public record LogoutCommand(string RefreshToken) : IRequest<Result<string>>;
}
