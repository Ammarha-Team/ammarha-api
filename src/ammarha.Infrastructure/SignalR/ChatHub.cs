using ammarha.Application.Features.Chat.Commands.SendMessage;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace ammarha.Infrastructure.SignalR
{
    public class ChatHub : Hub
    {
        private readonly IMediator _mediator;
        public ChatHub(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task SendMessage(string receiverId, string content)
        {
            Console.WriteLine("SendMessage called");

            var senderId = Context.UserIdentifier;

            if (senderId == null)
                throw new HubException("Unauthorized");

            var result = await _mediator.Send(new SendMessageCommand(senderId, receiverId, content));

            if (!result.IsSuccess)
                throw new HubException(result.Errors.First().Message);

            await Clients.User(receiverId).SendAsync("ReceiveMessage", result.Value);

            await Clients.User(senderId).SendAsync("ReceiveMessage", result.Value);
        }
    }
}
