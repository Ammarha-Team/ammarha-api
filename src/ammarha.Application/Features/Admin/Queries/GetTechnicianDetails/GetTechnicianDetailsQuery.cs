using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Admin.Queries.GetTechnicianDetails
{
    public record GetTechnicianDetailsQuery(Guid TechnicianId) : IRequest<Result<TechnicianDetailsDto>>;
}
