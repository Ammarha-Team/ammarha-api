using ammarha.Application.Common.Results;
using ammarha.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;

namespace ammarha.Application.Features.ServiceRequests.Commands.CreateServiceRequest
{
    public record CreateServiceRequestCommand(
        Guid ServiceCategoryId,
        string ProblemDescription,
        Guid AddressId,
        DateOnly PreferredDate,
        TimeOnly PreferredTime,
        RequestType RequestType,
        List<FileDto>? Images
    ) : IRequest<Result<Guid>>;
}
