using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Technicians.Queries.GetTechnicianProfile
{
    public record GetTechnicianProfileQuery : IRequest<Result<TechnicianProfileDto>>;
}
