using ammarha.Domain.Entities;

namespace ammarha.Application.Common.Contracts
{
    public interface IConversationRepository : IRepository<Conversation>
    {
        Task<Conversation?> GetConversationAsync(string clientId, string technicianId);
        Task<List<Conversation>> GetUserConversationsAsync(string userId);
    }
}
