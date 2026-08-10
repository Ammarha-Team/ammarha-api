using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using ammarha.Domain.Enums;
using MediatR;

namespace ammarha.Application.Features.Admin.Commands.SuspendAccount
{
    public class SuspendAccountHandler : IRequestHandler<SuspendAccountCommand, Result<bool>>
    {
        private readonly IUserService _userService;
        public SuspendAccountHandler(IUserService userService)
        {
            _userService = userService;
        }
        public async Task<Result<bool>> Handle(SuspendAccountCommand request, CancellationToken cancellationToken)
        {
            var success = await _userService.UpdateAccountStatusAsync(request.UserId, AccountStatus.Suspended);

            if (!success)
                return Result<bool>.Failure(new List<Error> { new Error("User.NotFound", "Failed to suspend account.", ErrorType.NotFound) });
            return Result<bool>.Success(success);
        }
    }
}
