namespace ammarha.Application.Features.Admin.Queries.GetTechnicianDetails
{
    public class TechnicianDetailsDto
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? Location { get; set; }
        public string ProfessionName { get; set; } = string.Empty;
        public double Rating { get; set; }
        public int YearsOfExperience { get; set; }

        // Statistics

        public int TotalRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int RatingsCount { get; set; }
        public double AverageRating { get; set; }

        public List<RecentRequestDto> RecentRequests { get; set; } = new();
    }
}
