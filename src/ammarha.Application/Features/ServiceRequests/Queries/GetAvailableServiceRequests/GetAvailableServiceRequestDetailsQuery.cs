using ammarha.Application.Common.Results;
using MediatR;
using System;

namespace ammarha.Application.Features.ServiceRequests.Queries.GetAvailableServiceRequests
{
    public record GetAvailableServiceRequestDetailsQuery(Guid Id) : IRequest<Result<AvailableServiceRequestDetailsDto>>;
}
