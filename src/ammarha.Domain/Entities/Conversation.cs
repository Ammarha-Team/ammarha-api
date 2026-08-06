using ammarha.Domain.Common;

namespace ammarha.Domain.Entities
{
    public class Conversation : BaseEntity
    {
        public string ClientId { get; set; }
        public string TechnicianId { get; set; }
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
