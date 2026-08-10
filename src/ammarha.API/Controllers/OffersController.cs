using ammarha.API.Common.Extensions;
using ammarha.API.DTOs.Offers;
using ammarha.Application.Features.Offers.Commands.SubmitOffer;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ammarha.API.Controllers
{
    [Route("api/service-requests/{requestId}/offers")]
    [ApiController]
    [Authorize(Roles = "Technician")]
    public class OffersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OffersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> SubmitOffer(Guid requestId, [FromBody] SubmitOfferRequest request)
        {
            var command = new SubmitOfferCommand(
                requestId,
                request.Price,
                request.DurationInMinutes,
                request.Notes
            );

            var result = await _mediator.Send(command);
            return result.ToApiResponse();
        }
    }
}
