using FluentValidation;

namespace ammarha.Application.Features.Technicians.Commands.AddPortfolioImage
{
    public class AddPortfolioImageCommandValidator : AbstractValidator<AddPortfolioImageCommand>
    {
        private static readonly string[] AllowedContentTypes =
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        private const long MaxFileSize = 5 * 1024 * 1024;

        public AddPortfolioImageCommandValidator()
        {
            RuleFor(x => x.Image)
                .NotNull()
                .WithMessage("Image is required.");

            When(x => x.Image is not null, () =>
            {
                RuleFor(x => x.Image.Content)
                    .NotEmpty()
                    .WithMessage("Image content is required.");

                RuleFor(x => x.Image.ContentType)
                    .NotEmpty()
                    .Must(IsAllowedContentType)
                    .WithMessage("Only JPG, PNG and WEBP images are allowed.");

                RuleFor(x => x.Image.Content)
                    .Must(content => content.Length <= MaxFileSize)
                    .WithMessage("Image size cannot exceed 5 MB.");

                RuleFor(x => x.Image.FileName)
                    .NotEmpty()
                    .MaximumLength(255)
                    .WithMessage("Invalid file name.");

                RuleFor(x => x.Image.Title)
                    .MaximumLength(100)
                    .When(x => x.Image.Title is not null);

                RuleFor(x => x.Image.Description)
                    .MaximumLength(500)
                    .When(x => x.Image.Description is not null);
            });
        }

        private static bool IsAllowedContentType(string contentType)
        {
            return AllowedContentTypes.Contains(
                contentType,
                StringComparer.OrdinalIgnoreCase);
        }
    }
}
