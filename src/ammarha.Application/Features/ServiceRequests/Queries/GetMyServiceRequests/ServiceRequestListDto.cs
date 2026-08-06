using System;

namespace ammarha.Application.Features.ServiceRequests.Queries.GetMyServiceRequests
{
    public class ServiceRequestListDto
    {
        public Guid RequestId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string ProblemDescription { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateOnly PreferredDate { get; set; }
        public TimeOnly PreferredTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public ammarha.Domain.Enums.RequestType RequestType { get; set; }
        public string? ThumbnailImage { get; set; }
    }
}
