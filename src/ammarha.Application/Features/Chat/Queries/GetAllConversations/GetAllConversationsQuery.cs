using ammarha.Application.Common.Results;
using ammarha.Application.Features.Chat.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ammarha.Application.Features.Chat.Queries.GetAllConversations
{
    public record GetAllConversationsQuery : IRequest<Result<List<ConversationDto>>>;
}
