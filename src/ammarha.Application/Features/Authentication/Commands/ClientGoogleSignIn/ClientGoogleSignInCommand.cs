using ammarha.Application.Common.Models;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.ClientGoogleSignIn
{
    public record ClientGoogleSignInCommand : GoogleSignInRequest, IRequest<Result<AuthResponse>>;
}
