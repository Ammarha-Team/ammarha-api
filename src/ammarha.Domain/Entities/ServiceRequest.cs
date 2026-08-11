using ammarha.Domain.Common;
using ammarha.Domain.Enums;

namespace ammarha.Domain.Entities
{
    public class ServiceRequest : BaseEntity
    {
        public string ClientId { get; set; } = string.Empty;

        public Guid ServiceCategoryId { get; set; }
        public ServiceCategory ServiceCategory { get; set; } = null!;

        public string ProblemDescription { get; set; } = string.Empty;

        public Guid AddressId { get; set; }
        public Address Address { get; set; } = null!;

        public DateOnly PreferredDate { get; set; }
        public TimeOnly PreferredTime { get; set; }

        public RequestType RequestType { get; set; }

        public Guid? TechnicianId { get; set; }
        public Technician? Technician { get; set; }

        public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.PendingOffers;

        public ICollection<ServiceRequestImage> Images { get; set; } = new List<ServiceRequestImage>();

        public ICollection<Offer> Offers { get; set; } = new List<Offer>();
    }
}
