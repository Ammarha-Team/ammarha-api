using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Results;
using ammarha.Application.Features.Chat.DTOs;
using MediatR;

namespace ammarha.Application.Features.Chat.Queries.GetConversation
{
    public class GetConversationHandler : IRequestHandler<GetConversationQuery, Result<List<MessageDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetConversationHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<List<MessageDto>>> Handle(GetConversationQuery request, CancellationToken cancellationToken)
        {
            var messages = await _unitOfWork.MessageRepository.GetMessagesAsync(request.ConversationId);

            var result = messages.Select(x => new MessageDto
            {
                Id = x.Id,
                SenderId = x.SenderId,
                ReceiverId = x.ReceiverId,
                Content = x.Content,
                IsSeen = x.IsSeen,
                CreatedAt = x.CreatedAt
            }).ToList();

            return Result<List<MessageDto>>.Success(result);
        }
    }
}
