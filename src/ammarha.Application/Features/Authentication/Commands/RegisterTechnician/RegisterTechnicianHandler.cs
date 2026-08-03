using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Models;
using ammarha.Application.Common.Results;
using ammarha.Domain.Enums;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.RegisterTechnician
{
    public class RegisterTechnicianHandler : IRequestHandler<RegisterTechnicianCommand, Result<string>>
    {
        private readonly IIdentityService _identityService;

        public RegisterTechnicianHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<Result<string>> Handle(RegisterTechnicianCommand request, CancellationToken cancellationToken)
        {
            return await _identityService.RegisterAsync(request, UserRole.Technician.ToString());
        }
    }
}
