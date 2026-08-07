using ammarha.Application.Common.Contracts;
using ammarha.Domain.Entities;
using ammarha.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;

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

        public async Task<List<Message>> GetUnreadMessagesAsync(Guid conversationId, string receiverId)
        {
            return await _dbContext.Messages
                .Where(x =>
                    x.ConversationId == conversationId &&
                    x.ReceiverId == receiverId &&
                    !x.IsSeen)
                .ToListAsync();
        }

        public void UpdateRange(IEnumerable<Message> messages)
        {
            _dbContext.Messages.UpdateRange(messages);
        }
    }
}
