using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using FluentValidation;
using MediatR;

namespace ammarha.Application.Features.User.Commands.UploadProfilePicture
{
    public class UploadProfilePictureHandler : IRequestHandler<UploadProfilePictureCommand, Result<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageStorageService _imageStorageService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IValidator<UploadProfilePictureCommand> _validator;
        private readonly IUserService _userService;
        public UploadProfilePictureHandler(IUnitOfWork unitOfWork,
            IImageStorageService imageStorageService,
            ICurrentUserService currentUserService,
            IValidator<UploadProfilePictureCommand> validator,
            IUserService userService)
        {
            _unitOfWork = unitOfWork;
            _imageStorageService = imageStorageService;
            _currentUserService = currentUserService;
            _validator = validator;
            _userService = userService;
        }
        public async Task<Result<string>> Handle(UploadProfilePictureCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(x => new Error(x.PropertyName, x.ErrorMessage, ErrorType.Validation)).ToList();
                return Result<string>.Failure(errors);
            }

            var userId = _currentUserService.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Result<string>.Failure(new List<Error> { new Error("Unauthorized", "User is not authorized.", ErrorType.Unauthorized) });
            }

            var file = request.ProfilePicture;

            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            var fileName = $"{Guid.NewGuid()}{fileExtension}";

            var imageUrl = await _imageStorageService.UploadImageAsync(file.Content, fileName, file.ContentType, "ammarha/profile-pictures");

            if (string.IsNullOrWhiteSpace(imageUrl))
                return Result<string>.Failure(new List<Error> { new Error("Filed", "Failed to upload profile picture.", ErrorType.Failure) });

            var success = await _userService.UpdateProfilePictureAsync(userId, imageUrl);

            if (!success)
                return Result<string>.Failure(new List<Error> { new Error("User.UpdateFailed", "Failed to update user profile picture", ErrorType.Failure) });

            return Result<string>.Success(imageUrl);
        }
    }
}
