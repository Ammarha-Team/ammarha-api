using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using ammarha.Domain.Enums;
using MediatR;

namespace ammarha.Application.Features.Admin.Commands.ActivateAccount
{
    public class ActivateAccountHandler : IRequestHandler<ActivateAccountCommand, Result<bool>>
    {
        private readonly IUserService _userService;
        public ActivateAccountHandler(IUserService userService)
        {
            _userService = userService;
        }
        public async Task<Result<bool>> Handle(ActivateAccountCommand request, CancellationToken cancellationToken)
        {
            var success = await _userService.UpdateAccountStatusAsync(request.UserId, AccountStatus.Active);

            if (!success)
                return Result<bool>.Failure(new List<Error> { new Error("User.NotFound", "Failed to activate account.", ErrorType.NotFound) });
            return Result<bool>.Success(success);
        }
    }
}
