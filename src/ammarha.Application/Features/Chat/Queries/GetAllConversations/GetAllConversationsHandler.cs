using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using ammarha.Application.Features.Chat.DTOs;
using MediatR;

namespace ammarha.Application.Features.Chat.Queries.GetAllConversations
{
    public class GetAllConversationsHandler : IRequestHandler<GetAllConversationsQuery, Result<List<ConversationDto>>>
    {
        private ICurrentUserService _currentUserService;
        private readonly IUnitOfWork _unitOfWork;
        public GetAllConversationsHandler(ICurrentUserService currentUserService, IUnitOfWork unitOfWork)
        {
            _currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<List<ConversationDto>>> Handle(GetAllConversationsQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;

            if (string.IsNullOrWhiteSpace(currentUserId))
                return Result<List<ConversationDto>>.Failure(new List<Error> { new Error("Not.Found", "User not found.", ErrorType.NotFound) });

            var conversations = await _unitOfWork.ConversationRepository
                .GetUserConversationsAsync(currentUserId);
            if (!conversations.Any())
                return Result<List<ConversationDto>>.Success(new List<ConversationDto>());

            var otherUserIds = conversations
                .Select(c => c.ClientId == currentUserId
                    ? c.TechnicianId
                    : c.ClientId)
                .Distinct()
                .ToList();

            var users = await _currentUserService.GetUsersByIdsAsync(otherUserIds);

            var usersDictionary = users.ToDictionary(x => x.Id);

            var chatList = conversations
                .Select(conversation =>
                {
                    var otherUserId = conversation.ClientId == currentUserId
                        ? conversation.TechnicianId
                        : conversation.ClientId;

                    usersDictionary.TryGetValue(otherUserId, out var otherUser);

                    var lastMessage = conversation.Messages
                        .OrderByDescending(x => x.CreatedAt)
                        .FirstOrDefault();

                    return new ConversationDto
                    {
                        Id = conversation.Id,

                        OtherUserId = otherUserId,

                        OtherUserName = otherUser?.FullName ?? "Unknown",

                        LastMessage = lastMessage?.Content,

                        LastMessageDate = lastMessage?.CreatedAt,

                        UnreadCount = conversation.Messages.Count(m =>
                            m.ReceiverId == currentUserId &&
                            !m.IsSeen)
                    };
                })
                .OrderByDescending(x => x.LastMessageDate)
                .ToList();

            return Result<List<ConversationDto>>.Success(chatList);
        }
    }
}
