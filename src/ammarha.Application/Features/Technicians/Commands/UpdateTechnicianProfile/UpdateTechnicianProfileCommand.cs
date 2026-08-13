using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Technicians.Commands.UpdateTechnicianProfile
{
    public record UpdateTechnicianProfileCommand(string? FullName, string? PhoneNumber, string? Location, string? Bio) : IRequest<Result<bool>>;
}
