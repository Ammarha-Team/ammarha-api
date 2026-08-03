using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.ResendConfirmationEmail
{
    public record ResendConfirmationEmailCommand(string Email) : IRequest<Result<string>>;
}
