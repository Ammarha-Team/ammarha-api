using ammarha.Domain.Enums;

namespace ammarha.Application.Features.Admin.Queries.GetAllServiceRequests
{
    public class AdminServiceRequestDto
    {
        public Guid Id { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string? PictureUrl { get; set; }
        public string? TechnicianName { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public string Status { get; set; }
        public DateOnly PreferredDate { get; set; }
        public TimeOnly PreferredTime { get; set; }
    }
}
