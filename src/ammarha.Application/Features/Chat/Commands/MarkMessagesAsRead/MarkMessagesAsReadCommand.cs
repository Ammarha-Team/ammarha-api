using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Chat.Commands.MarkMessagesAsRead
{
    public record MarkMessagesAsReadCommand(Guid ConversationId, string ReaderId) : IRequest<Result<Unit>>;
}
