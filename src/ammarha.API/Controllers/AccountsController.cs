using ammarha.API.Common.Extensions;
using ammarha.Application.Features.User.Commands.UploadProfilePicture;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ammarha.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AccountsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AccountsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("upload-profile-picture")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadProfilePicture(IFormFile image)
        {
            await using var stream = new MemoryStream();

            await image.CopyToAsync(stream);

            var fileDto = new FileDto
            {
                Content = stream.ToArray(),
                FileName = image.FileName,
                ContentType = image.ContentType
            };

            return (await _mediator.Send(new UploadProfilePictureCommand(fileDto))).ToApiResponse();
        }
    }
}
