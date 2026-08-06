using ammarha.Domain.Common;

namespace ammarha.Domain.Entities
{
    public class Message : BaseEntity
    {
        public Guid ConversationId { get; set; }

        public Conversation Conversation { get; set; }

        public string SenderId { get; set; }

        public string ReceiverId { get; set; }

        public string? Content { get; set; }

        public bool IsSeen { get; set; }

        public DateTime? SeenAt { get; set; }
    }
}
