using ammarha.API.Common.Extensions;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Features.Chat.Queries.GetAllConversations;
using ammarha.Application.Features.Chat.Queries.GetConversation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ammarha.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IImageStorageService _imageStorageService;
        public ChatController(IMediator mediator, IImageStorageService imageStorageService)
        {
            _mediator = mediator;
            _imageStorageService = imageStorageService;
        }

        [HttpGet("conversationId")]
        public async Task<IActionResult> GetConversation(Guid conversationId)
            => (await _mediator.Send(new GetConversationQuery(conversationId))).ToApiResponse();

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAllConversations()
            => (await _mediator.Send(new GetAllConversationsQuery())).ToApiResponse();

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile file,CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is empty");


            using var memoryStream = new MemoryStream();

            await file.CopyToAsync(memoryStream, cancellationToken);


            var url = await _imageStorageService.UploadImageAsync(
                memoryStream.ToArray(),
                file.FileName,
                file.ContentType,
                "chat",
                cancellationToken
            );


            return Ok(new
            {
                filePath = url,
                fileName = file.FileName,
                fileType = file.ContentType
            });
        }
    }
}
