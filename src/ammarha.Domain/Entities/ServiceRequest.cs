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

        // Optional reference to the saved address
        public Guid? AddressId { get; set; }
        public Address? Address { get; set; }

        // Location snapshot at the time of request
        public string AddressLine { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        public double Latitude { get; set; }
        public double Longitude { get; set; }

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
