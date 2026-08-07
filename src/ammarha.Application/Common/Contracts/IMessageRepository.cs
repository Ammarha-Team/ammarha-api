using ammarha.Domain.Entities;

namespace ammarha.Application.Common.Contracts
{
    public interface IMessageRepository : IRepository<Message>
    {
        Task<List<Message>> GetMessagesAsync(Guid conversationId);
        Task<List<Message>> GetUnreadMessagesAsync(Guid conversationId, string receiverId);
        void UpdateRange(IEnumerable<Message> messages);
    }
}
