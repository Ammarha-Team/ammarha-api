using FluentValidation;
using System;
using System.IO;
using System.Linq;
using ammarha.Domain.Enums;

namespace ammarha.Application.Features.ServiceRequests.Commands.CreateServiceRequest
{
    public class CreateServiceRequestCommandValidator : AbstractValidator<CreateServiceRequestCommand>
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/png", "image/gif", "image/webp" };
        private const long MaxFileSizeInBytes = 5 * 1024 * 1024; // 5 MB
        private const int MaxImageCount = 5;

        public CreateServiceRequestCommandValidator()
        {
            RuleFor(x => x.ServiceCategoryId)
                .NotEmpty().WithMessage("Service category is required.");

            RuleFor(x => x.ProblemDescription)
                .NotEmpty().WithMessage("Problem description is required.")
                .MaximumLength(2000).WithMessage("Problem description cannot exceed 2000 characters.");

            RuleFor(x => x.AddressId)
                .NotEmpty().WithMessage("Address is required.");

            RuleFor(x => x.PreferredDate)
                .NotEmpty().WithMessage("Preferred date is required.")
                .Must(date => date >= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Preferred date cannot be in the past.");

            RuleFor(x => x.RequestType)
                .IsInEnum().WithMessage("Invalid request type.")
                .Equal(RequestType.Public).WithMessage("Only Public Requests are supported in this sprint.");

            RuleFor(x => x.Images)
                .Must(images => images == null || images.Count <= MaxImageCount)
                .WithMessage($"You can upload a maximum of {MaxImageCount} images.")
                .DependentRules(() =>
                {
                    RuleForEach(x => x.Images)
                        .Must(img => img != null && img.Content != null && img.Content.Length > 0)
                        .WithMessage("One or more images are empty.")
                        .Must(img => IsExtensionAllowed(img.FileName))
                        .WithMessage($"Allowed image formats are: {string.Join(", ", AllowedExtensions)}")
                        .Must(img => IsContentTypeAllowed(img.ContentType))
                        .WithMessage("One or more files have an invalid image content type.")
                        .Must(img => img.Content.Length <= MaxFileSizeInBytes)
                        .WithMessage($"Image size cannot exceed {MaxFileSizeInBytes / (1024 * 1024)}MB.");
                });
        }

        private static bool IsContentTypeAllowed(string contentType)
        {
            if (string.IsNullOrEmpty(contentType)) return false;
            return AllowedContentTypes.Contains(contentType.ToLower());
        }

        private static bool IsExtensionAllowed(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return false;
            var ext = Path.GetExtension(fileName);
            return !string.IsNullOrEmpty(ext) && AllowedExtensions.Contains(ext.ToLower());
        }
    }
}
