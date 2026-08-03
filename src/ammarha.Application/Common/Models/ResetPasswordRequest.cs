using System.ComponentModel.DataAnnotations;

namespace ammarha.Application.Common.Models
{
    public record ResetPasswordRequest
    {
        public string UserId { get; set; }
        public string Token { get; set; }

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; }

        [Required]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        public string ConfirmNewPassword { get; set; }
    }
}
