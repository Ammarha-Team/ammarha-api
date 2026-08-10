namespace ammarha.Application.Features.Technicians.Queries.GetFeaturedTechnicians
{
    public class FeaturedTechnicianDto
    {
        public Guid Id { get; set; }

        public string UserId { get; set; }

        public string FullName { get; set; }

        public string? ProfilePictureUrl { get; set; }

        public string Profession { get; set; }

        public double Rating { get; set; }

        public string? Location { get; set; }

        public int YearsOfExperience { get; set; }
    }
}
