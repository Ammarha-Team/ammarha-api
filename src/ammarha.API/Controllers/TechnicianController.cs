using ammarha.API.Common.Extensions;
using ammarha.Application.Features.Technicians.Queries.GetFeaturedTechnicians;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ammarha.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TechnicianController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TechnicianController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("featured")]
        public async Task<IActionResult> GetFeaturedTechnicians()
            => (await _mediator.Send(new GetFeaturedTechniciansQuery())).ToApiResponse();
    }
}
