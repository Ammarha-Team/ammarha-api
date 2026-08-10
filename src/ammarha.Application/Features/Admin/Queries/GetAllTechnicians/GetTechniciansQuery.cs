using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Admin.Queries.GetAllTechnicians
{
    public record GetTechniciansQuery(int PageNumber = 1, int PageSize = 7) : IRequest<Result<PaginatedResult<TechnicianListItemDto>>>;
}
