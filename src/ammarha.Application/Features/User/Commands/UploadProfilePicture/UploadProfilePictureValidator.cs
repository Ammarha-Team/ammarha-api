using FluentValidation;

namespace ammarha.Application.Features.User.Commands.UploadProfilePicture
{
    public class UploadProfilePictureValidator : AbstractValidator<UploadProfilePictureCommand>
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/png", "image/gif", "image/webp" };
        private const long MaxFileSize = 5 * 1024 * 1024;

        public UploadProfilePictureValidator()
        {
            RuleFor(x => x.ProfilePicture)
                .NotNull()
                .WithMessage("Profile picture is required.")
                .DependentRules(() =>
                {
                    RuleFor(x => x.ProfilePicture.Content)
                        .NotEmpty()
                        .WithMessage("Profile picture is required.");

                    RuleFor(x => x.ProfilePicture.Content)
                        .Must(content => content.Length <= MaxFileSize)
                        .WithMessage("Profile picture cannot exceed 5 MB.");

                    RuleFor(x => x.ProfilePicture.ContentType)
                        .Must(contentType => AllowedContentTypes.Contains(contentType.ToLowerInvariant()))
                        .WithMessage("Only JPG, PNG and WEBP images are allowed.");

                    RuleFor(x => x.ProfilePicture.FileName)
                        .Must(fileName =>
                        {
                            var extension = Path.GetExtension(fileName).ToLowerInvariant();

                            return AllowedExtensions.Contains(extension);
                        }).WithMessage("Only JPG, PNG and WEBP images are allowed.");
                });
        }
    }
}
