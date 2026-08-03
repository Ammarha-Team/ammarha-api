using ammarha.Application.Common.Models;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Authentication.Commands.RegisterTechnician
{
    public record RegisterTechnicianCommand : RegistrationRequest, IRequest<Result<string>>;
}
