namespace ammarha.Application.Features.Technicians.Commands.AddPortfolioImage
{
    public class FileDto
    {
        public byte[] Content { get; set; } = Array.Empty<byte>();
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string? Title {  get; set; }
        public string? Description { get; set; }
    }
}
