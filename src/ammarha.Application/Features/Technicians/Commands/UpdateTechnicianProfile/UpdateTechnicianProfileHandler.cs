using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using FluentValidation;
using MediatR;

namespace ammarha.Application.Features.Technicians.Commands.UpdateTechnicianProfile
{
    public class UpdateTechnicianProfileHandler : IRequestHandler<UpdateTechnicianProfileCommand, Result<bool>>
    {
        private readonly IValidator<UpdateTechnicianProfileCommand> _validator;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;
        public UpdateTechnicianProfileHandler(IValidator<UpdateTechnicianProfileCommand> validator, ICurrentUserService currentUserService, IUnitOfWork unitOfWork, IUserService userService)
        {
            _validator = validator;
            _currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
            _userService = userService;
        }
        public async Task<Result<bool>> Handle(UpdateTechnicianProfileCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(x => new Error(x.PropertyName, x.ErrorMessage, ErrorType.Validation)).ToList();
                return Result<bool>.Failure(errors);
            }

            var userId = _currentUserService.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Result<bool>.Failure(new List<Error> { new Error("Unauthorized", "User is not authorized.", ErrorType.Unauthorized) });
            }

            var technician = await _unitOfWork.TechnicianRepository.GetByUserIdAsync(userId);
            if (technician is null)
            {
                return Result<bool>.Failure(new List<Error> { new Error("Not.Found", "Technician profile not found.", ErrorType.NotFound) });
            }

            if (request.Bio is not null)
            {
                technician.Bio = request.Bio;
                technician.UpdatedAt = DateTime.UtcNow;
            }
            await _userService.UpdateProfileAsync(userId, request.FullName, request.PhoneNumber, request.Location);

            await _unitOfWork.SaveAsync();

            return Result<bool>.Success(true);
        }
    }
}
