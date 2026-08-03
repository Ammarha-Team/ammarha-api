using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Models;
using ammarha.Application.Common.Results;
using ammarha.Domain.Enums;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.TechnicianGoogleSignIn
{
    public class TechnicianGoogleSignInHandler : IRequestHandler<TechnicianGoogleSignInCommand, Result<AuthResponse>>
    {
        private readonly IIdentityService _identityService;

        public TechnicianGoogleSignInHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<Result<AuthResponse>> Handle(TechnicianGoogleSignInCommand request, CancellationToken cancellationToken)
        {
            return await _identityService.SignInWithGoogleAsync(request, UserRole.Technician.ToString());
        }
    }
}
