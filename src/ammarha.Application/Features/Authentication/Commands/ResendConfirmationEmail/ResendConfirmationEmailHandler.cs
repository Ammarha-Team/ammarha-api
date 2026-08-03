using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.ResendConfirmationEmail
{
    public class ResendConfirmationEmailHandler : IRequestHandler<ResendConfirmationEmailCommand, Result<string>>
    {
        private readonly IIdentityService _identityService;

        public ResendConfirmationEmailHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<Result<string>> Handle(ResendConfirmationEmailCommand request, CancellationToken cancellationToken)
        {
            return await _identityService.ResendConfirmationEmailAsync(request.Email);
        }
    }
}
