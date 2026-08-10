using System;

namespace ammarha.Application.Features.ServiceRequests.Queries.GetServiceRequestDetails
{
    public class OfferDto
    {
        public Guid OfferId { get; set; }
        public Guid TechnicianId { get; set; }
        public string TechnicianName { get; set; } = string.Empty;
        public string? TechnicianProfilePicture { get; set; }
        public double Rating { get; set; }
        public int YearsOfExperience { get; set; }
        public string ProfessionName { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationInMinutes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
