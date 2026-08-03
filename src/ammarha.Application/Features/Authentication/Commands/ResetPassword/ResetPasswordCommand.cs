using ammarha.Application.Common.Models;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.ResetPassword
{
    public record ResetPasswordCommand : ResetPasswordRequest
        , IRequest<Result<string>>;
}
