using ammarha.API.Common.Extensions;
using ammarha.Application.Features.Professions.Queries.GetAllProfessions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ammarha.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProfessionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllProfessions()
            => (await _mediator.Send(new GetAllProfessionsQuery())).ToApiResponse();
    }
}
