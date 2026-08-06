using System;

namespace ammarha.Application.Features.ServiceRequests.Queries.GetAvailableServiceRequests
{
    public class AvailableServiceRequestListDto
    {
        public Guid RequestId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string ProblemDescription { get; set; } = string.Empty;
        public DateOnly PreferredDate { get; set; }
        public TimeOnly PreferredTime { get; set; }
        public string City { get; set; } = string.Empty;
        public string? ThumbnailImage { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
