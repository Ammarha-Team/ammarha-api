using ammarha.Application.Common.Contracts;
using ammarha.Domain.Entities;
using ammarha.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ammarha.Infrastructure.Repositories
{
    public class ConversationRepository : Repository<Conversation>, IConversationRepository
    {
        private readonly AmmarhaDbContext _dbContext;
        public ConversationRepository(AmmarhaDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Conversation?> GetConversationAsync(string clientId, string technicianId)
        {
            return await _dbContext.Conversations
            .FirstOrDefaultAsync(x =>
                (x.ClientId == clientId && x.TechnicianId == technicianId) 
                || (x.ClientId == technicianId && x.TechnicianId == clientId));
        }

        public async Task<List<Conversation>> GetUserConversationsAsync(string userId)
        {
            return await _dbContext.Conversations
                .Include(c => c.Messages)
                .Where(c =>
                    c.ClientId == userId ||
                    c.TechnicianId == userId)
                .ToListAsync();
        }
    }
}
