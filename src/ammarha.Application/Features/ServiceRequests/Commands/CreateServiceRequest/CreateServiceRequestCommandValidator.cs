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

            RuleFor(x => x)
            .Must(x =>
                x.AddressId.HasValue ^ x.NewAddress is not null)
            .WithMessage(
                "Provide either AddressId or NewAddress, but not both.");

            RuleFor(x => x.AddressId)
            .NotNull()
            .When(x => x.NewAddress is null)
            .WithMessage("Address is required.");

            When(x => x.NewAddress is not null, () =>
            {
                RuleFor(x => x.NewAddress!.Title)
                    .NotEmpty()
                    .WithMessage("Address title is required.")
                    .MaximumLength(100)
                    .WithMessage(
                        "Address title cannot exceed 100 characters.");

                RuleFor(x => x.NewAddress!.AddressLine)
                    .NotEmpty()
                    .WithMessage("Address line is required.")
                    .MaximumLength(500)
                    .WithMessage(
                        "Address line cannot exceed 500 characters.");

                RuleFor(x => x.NewAddress!.City)
                    .NotEmpty()
                    .WithMessage("City is required.")
                    .MaximumLength(100)
                    .WithMessage(
                        "City cannot exceed 100 characters.");

                RuleFor(x => x.NewAddress!.Country)
                    .NotEmpty()
                    .WithMessage("Country is required.")
                    .MaximumLength(100)
                    .WithMessage(
                        "Country cannot exceed 100 characters.");

                RuleFor(x => x.NewAddress!.Latitude)
                    .NotNull()
                    .WithMessage("Latitude is required.")
                    .InclusiveBetween(-90, 90)
                    .WithMessage(
                        "Latitude must be between -90 and 90.");

                RuleFor(x => x.NewAddress!.Longitude)
                    .NotNull()
                    .WithMessage("Longitude is required.")
                    .InclusiveBetween(-180, 180)
                    .WithMessage(
                        "Longitude must be between -180 and 180.");
            });

            RuleFor(x => x)
                .Must(x =>
                    (x.AddressId.HasValue && x.NewAddress is null) ||
                    (!x.AddressId.HasValue && x.NewAddress is not null))
                .WithMessage("Provide either AddressId or NewAddress, but not both.");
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
