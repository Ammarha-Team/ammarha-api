using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Models;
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
            var clientRequest = new RegistrationRequest
            {
                FullName = request.FullName,
                Email = request.Email,
                Password = request.Password,
                PhoneNumber = request.PhoneNumber,
                ConfirmPassword = request.ConfirmPassword
            };
            return await _identityService.RegisterAsync(clientRequest, UserRole.Client.ToString());
        }
    }
}
