using System;

namespace ammarha.Application.Features.ServiceRequests.Commands.CreateServiceRequest
{
    public class FileDto
    {
        public byte[] Content { get; set; } = Array.Empty<byte>();
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
    }
}
