using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Technicians.Queries.GetFeaturedTechnicians
{
    public record GetFeaturedTechniciansQuery(int Count = 6) : IRequest<Result<IEnumerable<FeaturedTechnicianDto>>>;
}
