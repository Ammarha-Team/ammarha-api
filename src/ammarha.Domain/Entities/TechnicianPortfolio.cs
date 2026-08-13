using ammarha.Domain.Common;

namespace ammarha.Domain.Entities
{
    public class TechnicianPortfolio : BaseEntity
    {
        public Guid TechnicianId { get; set; }
        public Technician Technician { get; set; }
        public string ImageUrl { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
    }
}
