using ammarha.Domain.Common;

namespace ammarha.Domain.Entities
{
    public class Technician : BaseEntity
    {
        public string UserId { get; set; }
        public Guid ProfessionId { get; set; }
        public Profession Profession { get; set; }
        public double Rating { get; set; } = 0;
        public string Location { get; set; }
        public int YearsOfExperience { get; set; }
    }
}
