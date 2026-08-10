using ammarha.Domain.Enums;

namespace ammarha.Application.Features.Admin.Queries.GetAllTechnicians
{
    public class TechnicianListItemDto
    {
        public Guid Id { get; set; }

        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }

        public string? Location { get; set; }
        public string? PhoneNumber { get; set; }

        public string ProfessionName { get; set; } = string.Empty;

        public double Rating { get; set; }
        public int YearsOfExperience { get; set; }

        public int CompletedRequestsCount { get; set; }

        public string AccountStatus { get; set; } = string.Empty;
    }
}
