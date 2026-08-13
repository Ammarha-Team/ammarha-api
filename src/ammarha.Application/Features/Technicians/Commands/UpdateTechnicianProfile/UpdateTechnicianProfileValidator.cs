using FluentValidation;

namespace ammarha.Application.Features.Technicians.Commands.UpdateTechnicianProfile
{
    public class UpdateTechnicianProfileValidator : AbstractValidator<UpdateTechnicianProfileCommand>
    {
        public UpdateTechnicianProfileValidator()
        {
            RuleFor(x => x.FullName)
                .MaximumLength(100)
                .WithMessage("Full name cannot exceed 100 characters.")
                .When(x => x.FullName is not null);

            RuleFor(x => x.PhoneNumber)
                .MaximumLength(20)
                .WithMessage("Phone number cannot exceed 20 characters.")
                .When(x => x.PhoneNumber is not null);

            RuleFor(x => x.Location)
                .MaximumLength(200)
                .WithMessage("Location cannot exceed 200 characters.")
                .When(x => x.Location is not null);

            RuleFor(x => x.Bio)
                .MaximumLength(500)
                .WithMessage("Bio cannot exceed 500 characters.")
                .When(x => x.Bio is not null);

            RuleFor(x => x)
                .Must(x =>
                    x.FullName is not null ||
                    x.PhoneNumber is not null ||
                    x.Bio is not null ||
                    x.Location is not null)
                .WithMessage("At least one field must be provided.");
        }
    }
}
