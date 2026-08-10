using System;
using System.Collections.Generic;

namespace ammarha.Application.Features.ServiceRequests.Queries.GetAvailableServiceRequests
{
    public class AvailableServiceRequestDetailsDto
    {
        public Guid RequestId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string ProblemDescription { get; set; } = string.Empty;
        public DateOnly PreferredDate { get; set; }
        public TimeOnly PreferredTime { get; set; }
        public string Address { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public List<string> Images { get; set; } = new List<string>();
        public string ClientName { get; set; } = string.Empty;
        public string? ClientProfilePicture { get; set; }
        public int OffersCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
