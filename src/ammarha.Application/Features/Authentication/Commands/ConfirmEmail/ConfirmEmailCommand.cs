using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.ConfirmEmail
{
    public record ConfirmEmailCommand(string UserId, string Token) : IRequest<Result<string>>;
}
