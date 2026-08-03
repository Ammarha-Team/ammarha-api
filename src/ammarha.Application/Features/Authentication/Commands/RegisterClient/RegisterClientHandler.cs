using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using ammarha.Domain.Enums;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.RegisterClient
{
    public class RegisterClientHandler : IRequestHandler<RegisterClientCommand, Result<string>>
    {
        private readonly IIdentityService _identityService;

        public RegisterClientHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }
        public async Task<Result<string>> Handle(RegisterClientCommand request, CancellationToken cancellationToken)
        {
            return await _identityService.RegisterAsync(request, UserRole.Client.ToString());
        }
    }
}
