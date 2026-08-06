namespace ammarha.Application.Features.Chat.DTOs
{
    public class ConversationDto
    {
        public Guid Id { get; set; }
        public string OtherUserId { get; set; }
        public string OtherUserName { get; set; }
        public string? LastMessage { get; set; }
        public DateTime? LastMessageDate { get; set; }
        public int UnreadCount { get; set; }
    }
}
