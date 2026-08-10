using ammarha.Application.Common.Results;
using MediatR;
using System;

namespace ammarha.Application.Features.Offers.Commands.SubmitOffer
{
    public record SubmitOfferCommand(
        Guid ServiceRequestId,
        decimal Price,
        int DurationInMinutes,
        string Notes
    ) : IRequest<Result<Guid>>;
}
