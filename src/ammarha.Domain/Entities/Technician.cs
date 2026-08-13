using ammarha.Domain.Common;

namespace ammarha.Domain.Entities
{
    public class Technician : BaseEntity
    {
        public string UserId { get; set; }
        public Guid ProfessionId { get; set; }
        public Profession Profession { get; set; }
        public double Rating { get; set; } = 0;
        public int YearsOfExperience { get; set; }
        public string? Bio { get; set; }
        public List<TechnicianPortfolio> Portfolio { get; set; } = new();
        public List<ServiceRequest> ServiceRequests { get; set; } = new();
    }
}
