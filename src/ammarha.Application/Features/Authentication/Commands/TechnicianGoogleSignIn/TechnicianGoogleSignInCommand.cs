using ammarha.Application.Common.Models;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.TechnicianGoogleSignIn
{
    public record TechnicianGoogleSignInCommand : GoogleSignInRequest, IRequest<Result<AuthResponse>>;
}
