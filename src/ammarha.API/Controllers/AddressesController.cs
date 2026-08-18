using ammarha.API.Common.Extensions;
using ammarha.Application.Features.Addresses.Queries.GetAllByUserId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ammarha.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AddressesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AddressesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetAll()
            => (await _mediator.Send(new GetAllAddressesQuery())).ToApiResponse();
    }
}
