using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Admin.Queries.GetAllServiceRequests
{
    public record GetServiceRequestsQuery(int PageNumber = 1, int PageSize = 8) : IRequest<Result<PaginatedResult<AdminServiceRequestDto>>>;
}
