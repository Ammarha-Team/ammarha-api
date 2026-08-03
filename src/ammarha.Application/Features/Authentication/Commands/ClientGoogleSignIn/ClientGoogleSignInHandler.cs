using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Models;
using ammarha.Application.Common.Results;
using ammarha.Domain.Enums;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.ClientGoogleSignIn
{
    public class ClientGoogleSignInHandler : IRequestHandler<ClientGoogleSignInCommand, Result<AuthResponse>>
    {
        private readonly IIdentityService _identityService;

        public ClientGoogleSignInHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<Result<AuthResponse>> Handle(ClientGoogleSignInCommand request, CancellationToken cancellationToken)
        {
            return await _identityService.SignInWithGoogleAsync(request, UserRole.Client.ToString());
        }
    }
}
