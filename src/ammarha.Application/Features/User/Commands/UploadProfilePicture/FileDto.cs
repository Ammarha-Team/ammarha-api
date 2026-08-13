namespace ammarha.Application.Features.User.Commands.UploadProfilePicture
{
    public class FileDto
    {
        public byte[] Content { get; set; } = Array.Empty<byte>();
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
    }
}
