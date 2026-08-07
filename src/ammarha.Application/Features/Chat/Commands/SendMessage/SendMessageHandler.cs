using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using ammarha.Application.Features.Chat.DTOs;
using ammarha.Domain.Entities;
using ammarha.Domain.Enums;
using MediatR;

namespace ammarha.Application.Features.Chat.Commands.SendMessage
{
    public class SendMessageHandler : IRequestHandler<SendMessageCommand, Result<MessageDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        public SendMessageHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }
        public async Task<Result<MessageDto>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Content) && string.IsNullOrWhiteSpace(request.FilePath))
            {
                return Result<MessageDto>.Failure(new List<Error>
                {
                    new Error("Message", "Message can't be empty.", ErrorType.Validation)
                });
            }

            var sender = await _currentUserService.GetUserByIdAsync(request.SenderId);

            if (sender == null)
                return Result<MessageDto>.Failure(new List<Error> { new Error("SenderId", "Sender not found.", ErrorType.NotFound) });

            var receiver = await _currentUserService.GetUserByIdAsync(request.ReceiverId);

            if (receiver == null)
                return Result<MessageDto>.Failure(new List<Error> { new Error("ReceiverId", "Receiver not found.", ErrorType.NotFound) });

            var conversation = await _unitOfWork
                .ConversationRepository
                .GetConversationAsync(request.SenderId, request.ReceiverId);

            if (conversation == null)
            {
                if (sender.Role != UserRole.Client.ToString())
                    return Result<MessageDto>.Failure(new List<Error> { new Error("Conversation", "Conversation doesn't exist.", ErrorType.NotFound) });

                conversation = new Conversation
                {
                    ClientId = request.SenderId,
                    TechnicianId = request.ReceiverId,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork
                    .ConversationRepository
                    .AddAsync(conversation);
            }

            var message = new Message
            {
                ConversationId = conversation.Id,

                SenderId = request.SenderId,
                ReceiverId = request.ReceiverId,

                Content = request.Content?.Trim(),

                FilePath = request.FilePath,
                FileName = request.FileName,
                FileType = request.FileType,

                IsSeen = false,

                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.MessageRepository.AddAsync(message);

            await _unitOfWork.SaveAsync();

            return Result<MessageDto>.Success(new MessageDto
            {
                Id = message.Id,
                SenderId = message.SenderId,
                ReceiverId = message.ReceiverId,

                Content = message.Content,

                FilePath = message.FilePath,
                FileName = message.FileName,
                FileType = message.FileType,

                CreatedAt = message.CreatedAt,
                IsSeen = false
            });
        }
    }
}
