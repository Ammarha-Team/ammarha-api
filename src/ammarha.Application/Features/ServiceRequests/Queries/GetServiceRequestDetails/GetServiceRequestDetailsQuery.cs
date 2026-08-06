using ammarha.Application.Common.Results;
using MediatR;
using System;

namespace ammarha.Application.Features.ServiceRequests.Queries.GetServiceRequestDetails
{
    public record GetServiceRequestDetailsQuery(Guid Id) : IRequest<Result<ServiceRequestDetailsDto>>;
}
