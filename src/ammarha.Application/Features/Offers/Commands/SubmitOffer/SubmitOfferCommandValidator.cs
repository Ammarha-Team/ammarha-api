using FluentValidation;

namespace ammarha.Application.Features.Offers.Commands.SubmitOffer
{
    public class SubmitOfferCommandValidator : AbstractValidator<SubmitOfferCommand>
    {
        public SubmitOfferCommandValidator()
        {
            RuleFor(x => x.ServiceRequestId)
                .NotEmpty().WithMessage("Service request is required.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.");

            RuleFor(x => x.DurationInMinutes)
                .GreaterThan(0).WithMessage("Duration must be greater than 0.");

            RuleFor(x => x.Notes)
                .NotEmpty().WithMessage("Notes are required.")
                .MaximumLength(1000).WithMessage("Notes cannot exceed 1000 characters.");
        }
    }
}
