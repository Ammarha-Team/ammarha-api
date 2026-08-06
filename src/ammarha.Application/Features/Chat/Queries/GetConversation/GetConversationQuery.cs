using ammarha.Application.Common.Results;
using ammarha.Application.Features.Chat.DTOs;
using MediatR;

namespace ammarha.Application.Features.Chat.Queries.GetConversation
{
    public record GetConversationQuery(Guid ConversationId) : IRequest<Result<List<MessageDto>>>;
}
