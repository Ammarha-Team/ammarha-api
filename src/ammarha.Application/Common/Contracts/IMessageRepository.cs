using ammarha.Domain.Entities;

namespace ammarha.Application.Common.Contracts
{
    public interface IMessageRepository : IRepository<Message>
    {
        Task<List<Message>> GetMessagesAsync(Guid conversationId);
    }
}
