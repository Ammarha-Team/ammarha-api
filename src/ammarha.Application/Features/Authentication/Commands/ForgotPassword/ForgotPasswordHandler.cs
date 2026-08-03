using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.ForgotPassword
{
    public class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand, Result<string>>
    {
        private readonly IIdentityService _identityService;

        public ForgotPasswordHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<Result<string>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            return await _identityService.ForgotPasswordAsync(request.Email);
        }
    }
}
