using ammarha.API.Common.Extensions;
using ammarha.Application.Features.Admin.Queries.GetAllTechnicians;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ammarha.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AdminController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("technicians")]
        public async Task<IActionResult> GetTechnicians([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 7)
            => (await _mediator.Send(new GetTechniciansQuery(pageNumber, pageSize))).ToApiResponse();
    }
}
