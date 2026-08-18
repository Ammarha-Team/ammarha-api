using ammarha.API.Common.Extensions;
using ammarha.Application.Features.Technicians.Commands.AddPortfolioImage;
using ammarha.Application.Features.Technicians.Commands.UpdateTechnicianProfile;
using ammarha.Application.Features.Technicians.Queries.GetFeaturedTechnicians;
using ammarha.Application.Features.Technicians.Queries.GetTechnicianProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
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

        [HttpGet("me/profile")]
        [Authorize(Roles = "Technician")]
        public async Task<IActionResult> GetMyProfile()
            => (await _mediator.Send(new GetTechnicianProfileQuery())).ToApiResponse();

        [HttpGet("featured")]
        public async Task<IActionResult> GetFeaturedTechnicians()
            => (await _mediator.Send(new GetFeaturedTechniciansQuery())).ToApiResponse();

        [Authorize(Roles = "Technician")]
        [HttpPatch("me/profile")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateTechnicianProfileCommand command)
            => (await _mediator.Send(command)).ToApiResponse();

        [Authorize(Roles = "Technician")]
        [HttpPost("me/portfolio")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddPortfolioImage(IFormFile image,[FromForm] string? title,[FromForm] string? description)
        {

            await using var stream = new MemoryStream();

            await image.CopyToAsync(stream);

            var fileDto = new FileDto
            {
                Content = stream.ToArray(),
                FileName = image.FileName,
                ContentType = image.ContentType,
                Title = title,
                Description = description
            };

            return (await _mediator.Send(new AddPortfolioImageCommand(fileDto))).ToApiResponse();
        }

    }
}
