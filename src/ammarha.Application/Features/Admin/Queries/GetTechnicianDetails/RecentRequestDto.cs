using ammarha.Domain.Enums;

namespace ammarha.Application.Features.Admin.Queries.GetTechnicianDetails
{
    public class RecentRequestDto
    {
        public Guid Id { get; set; }
        public string ProblemDescription { get; set; } = string.Empty;
        public RequestType RequestType { get; set; }
        public ServiceRequestStatus Status { get; set; }
        public DateOnly PreferredDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
