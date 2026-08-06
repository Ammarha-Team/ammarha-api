using ammarha.Application.Common.Contracts;
using ammarha.Domain.Entities;
using ammarha.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ammarha.Infrastructure.Repositories
{
    public class MessageRepository : Repository<Message>, IMessageRepository
    {
        private readonly AmmarhaDbContext _dbContext;
        public MessageRepository(AmmarhaDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<Message>> GetMessagesAsync(Guid conversationId)
        {
            return await _dbContext.Messages.Where(m => m.ConversationId == conversationId).OrderBy(m => m.CreatedAt).ToListAsync();
        }
    }
}
