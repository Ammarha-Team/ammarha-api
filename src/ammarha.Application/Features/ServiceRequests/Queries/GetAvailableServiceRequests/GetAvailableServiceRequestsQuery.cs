using ammarha.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;

namespace ammarha.Application.Features.ServiceRequests.Queries.GetAvailableServiceRequests
{
    public record GetAvailableServiceRequestsQuery(
        Guid? ServiceCategoryId,
        string? Search
    ) : IRequest<Result<List<AvailableServiceRequestListDto>>>;
}
