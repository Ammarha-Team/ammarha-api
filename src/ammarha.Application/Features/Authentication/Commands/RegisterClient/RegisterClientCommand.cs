using ammarha.Application.Common.Models;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.RegisterClient
{
    public record RegisterClientCommand : RegistrationRequest, IRequest<Result<string>>;
}
