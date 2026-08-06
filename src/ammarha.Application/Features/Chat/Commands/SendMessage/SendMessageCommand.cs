using ammarha.Application.Common.Results;
using ammarha.Application.Features.Chat.DTOs;
using MediatR;

namespace ammarha.Application.Features.Chat.Commands.SendMessage
{
    public record SendMessageCommand(string SenderId, string ReceiverId, string Content) : IRequest<Result<MessageDto>>;
}
