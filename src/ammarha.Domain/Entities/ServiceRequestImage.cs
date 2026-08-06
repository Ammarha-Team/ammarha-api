using ammarha.Domain.Common;

namespace ammarha.Domain.Entities
{
    public class ServiceRequestImage : BaseEntity
    {
        public Guid ServiceRequestId { get; set; }
        public ServiceRequest ServiceRequest { get; set; } = null!;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
