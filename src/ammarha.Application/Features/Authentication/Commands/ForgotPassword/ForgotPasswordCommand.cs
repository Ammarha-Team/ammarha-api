using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.ForgotPassword
{
    public record ForgotPasswordCommand(string Email) : IRequest<Result<string>>;
}
