using ammarha.Application.Common.Contracts;
using ammarha.Application.Features.Chat.Commands.MarkMessagesAsRead;
using ammarha.Application.Features.Chat.Commands.SendMessage;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace ammarha.Infrastructure.SignalR
{
    public class ChatHub : Hub
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        public ChatHub(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }
        public async Task SendMessage(string receiverId, string? content, string? filePath, string? fileName, string? fileType)
        {
            Console.WriteLine("SendMessage called");

            var senderId = Context.UserIdentifier;

            if (senderId == null)
                throw new HubException("Unauthorized");

            var result = await _mediator.Send(new SendMessageCommand(senderId, receiverId, content, filePath, fileName, fileType));

            if (!result.IsSuccess)
                throw new HubException(result.Errors.First().Message);

            await Clients.User(receiverId).SendAsync("ReceiveMessage", result.Value);

            await Clients.User(senderId).SendAsync("ReceiveMessage", result.Value);
        }

        public async Task MarkAsRead(Guid conversationId)
        {
            var readerId = Context.UserIdentifier;

            if (readerId == null)
                throw new HubException("Unauthorized");

            var result = await _mediator.Send(new MarkMessagesAsReadCommand(conversationId, readerId));

            if (!result.IsSuccess)
                throw new HubException(result.Errors.First().Message);

            var conversation = await _unitOfWork.ConversationRepository.GetAsync(conversationId);

            if (conversation == null)
                throw new HubException("Conversation not found");

            var otherUser =
                conversation.ClientId == readerId
                    ? conversation.TechnicianId
                    : conversation.ClientId;

            await Clients.User(otherUser).SendAsync("MessagesSeen", conversationId);
            await Clients.User(readerId).SendAsync("MessagesSeen", conversationId);
        }

        public async Task JoinConversation(Guid conversationId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, conversationId.ToString());
        }

        public async Task Typing(Guid conversationId)
        {
            var userId = Context.UserIdentifier;

            if (userId == null)
                throw new HubException("Unauthorized");

            await Clients.OthersInGroup(conversationId.ToString()).SendAsync("UserTyping", userId);
        }

        public async Task StopTyping(Guid conversationId)
        {
            var userId = Context.UserIdentifier;

            if (userId == null)
                throw new HubException("Unauthorized");

            await Clients.OthersInGroup(conversationId.ToString()).SendAsync("UserStopTyping", userId);
        }

        public async override Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;

            if (!string.IsNullOrEmpty(userId))
            {
                var connectionId = Context.ConnectionId;
                bool firstConnection = false;

                lock (UserPresence.OnlineUsers)
                {
                    if (!UserPresence.OnlineUsers.ContainsKey(userId))
                    {
                        UserPresence.OnlineUsers[userId] = new HashSet<string>();
                        firstConnection = true;
                    }

                    UserPresence.OnlineUsers[userId].Add(connectionId);
                }

                if (firstConnection)
                {
                    await Clients.All.SendAsync("UserOnline", userId);
                }
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.UserIdentifier;

            if (!string.IsNullOrEmpty(userId))
            {
                bool becameOffline = false;

                lock (UserPresence.OnlineUsers)
                {
                    if (UserPresence.OnlineUsers.TryGetValue(userId, out var connections))
                    {
                        connections.Remove(Context.ConnectionId);

                        if (connections.Count == 0)
                        {
                            UserPresence.OnlineUsers.Remove(userId);
                            becameOffline = true;
                        }
                    }
                }

                if (becameOffline)
                {
                    await Clients.All.SendAsync("UserOffline", userId);
                }
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
