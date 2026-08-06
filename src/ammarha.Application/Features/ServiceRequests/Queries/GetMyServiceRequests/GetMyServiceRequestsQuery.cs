using ammarha.Application.Common.Results;
using ammarha.Domain.Enums;
using MediatR;
using System.Collections.Generic;

namespace ammarha.Application.Features.ServiceRequests.Queries.GetMyServiceRequests
{
    public record GetMyServiceRequestsQuery(
        ServiceRequestStatus? Status,
        string? Search
    ) : IRequest<Result<List<ServiceRequestListDto>>>;
}
