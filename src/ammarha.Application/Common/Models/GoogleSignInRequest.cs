using System.ComponentModel.DataAnnotations;

namespace ammarha.Application.Common.Models
{
    public record GoogleSignInRequest
    {
        public string IdToken { get; set; }
        //public string Role { get; set; }
        public string? Location { get; set; }
        public Guid ProfessionId { get; set; }
        public int YearsOfExperience { get; set; }
    }
}
