using ammarha.API.Common.Extensions;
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
        public ChatController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("conversationId")]
        public async Task<IActionResult> GetConversation(Guid conversationId)
            => (await _mediator.Send(new GetConversationQuery(conversationId))).ToApiResponse();

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAllConversations()
            => (await _mediator.Send(new GetAllConversationsQuery())).ToApiResponse();
    }
}
