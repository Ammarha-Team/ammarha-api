namespace ammarha.Application.Features.Technicians.Queries.GetTechnicianProfile
{
    public class TechnicianProfileDto
    {
        public Guid Id { get; set; }

        public string FullName { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string Profession { get; set; }
        public double Rating { get; set; }
        public int CompletedTasksCount { get; set; }
        public int YearsOfExperience { get; set; }
        public string? Location { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Bio { get; set; }
        public List<PortfolioItemDto> Portfolio { get; set; } = new();
    }
}
