namespace ammarha.Application.Features.Chat.DTOs
{
    public class MessageDto
    {
        public Guid Id { get; set; }
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
        public string? Content { get; set; }
        public string? FilePath { get; set; }
        public string? FileName { get; set; }
        public string? FileType { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsSeen { get; set; }
    }
}
