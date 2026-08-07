using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Chat.Commands.MarkMessagesAsRead
{
    public class MarkMessagesAsReadHandler : IRequestHandler<MarkMessagesAsReadCommand, Result<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public MarkMessagesAsReadHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<Unit>> Handle(MarkMessagesAsReadCommand request, CancellationToken cancellationToken)
        {
            var messages = await _unitOfWork.MessageRepository.GetUnreadMessagesAsync(request.ConversationId, request.ReaderId);

            if (!messages.Any())
                return Result<Unit>.Success(Unit.Value);

            foreach (var message in messages)
            {
                message.IsSeen = true;
                message.SeenAt = DateTime.UtcNow;
            }

            await _unitOfWork.SaveAsync();

            return Result<Unit>.Success(Unit.Value);
        }
    }
}
