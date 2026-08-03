using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.Logout
{
    public class LogoutHandler : IRequestHandler<LogoutCommand, Result<string>>
    {
        private readonly IIdentityService _identityService;

        public LogoutHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }
        public Task<Result<string>> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            return _identityService.LogoutAsync(request.RefreshToken);
        }
    }
}
