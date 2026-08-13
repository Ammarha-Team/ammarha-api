namespace ammarha.Application.Features.Technicians.Queries.GetTechnicianProfile
{
    public class PortfolioItemDto
    {
        public Guid Id { get; set; }
        public string ImageUrl { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
    }
}
