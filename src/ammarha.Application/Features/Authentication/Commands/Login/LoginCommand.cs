using ammarha.Application.Common.Models;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.Login
{
    public record LoginCommand : AuthRequest, IRequest<Result<AuthResponse>>;
}
