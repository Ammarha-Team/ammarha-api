using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using ammarha.Domain.Entities;
using ammarha.Domain.Enums;
using FluentValidation;
using MediatR;

namespace ammarha.Application.Features.ServiceRequests.Commands.CreateServiceRequest
{
    public class CreateServiceRequestHandler : IRequestHandler<CreateServiceRequestCommand, Result<Guid>>
    {
        private const string ServiceRequestsFolderName = "service-requests";

        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly IImageStorageService _imageStorageService;
        private readonly IValidator<CreateServiceRequestCommand> _validator;

        public CreateServiceRequestHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IImageStorageService imageStorageService,
            IValidator<CreateServiceRequestCommand> validator)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _imageStorageService = imageStorageService;
            _validator = validator;
        }

        public async Task<Result<Guid>> Handle(CreateServiceRequestCommand request, CancellationToken cancellationToken)
        {
            // 1. Validate the command
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .Select(x => new Error(x.PropertyName, x.ErrorMessage, ErrorType.Validation))
                    .ToList();
                return Result<Guid>.Failure(errors);
            }

            // 2. Retrieve currently logged-in user
            var clientId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(clientId))
            {
                return Result<Guid>.Failure(new List<Error> 
                { 
                    new Error("Unauthorized", "User is not authenticated.", ErrorType.Unauthorized) 
                });
            }

            // 3. Validate service category exists
            var categoryExists = await _unitOfWork.ServiceCategoryRepository.ExistsAsync(request.ServiceCategoryId);
            if (!categoryExists)
            {
                return Result<Guid>.Failure(new List<Error> 
                { 
                    new Error("ServiceCategory", "Selected service category was not found.", ErrorType.NotFound) 
                });
            }

            Address? savedAddress = null;

            string addressLine;
            string city;
            string country;
            double latitude;
            double longitude;

            if (request.AddressId.HasValue)
            {
                savedAddress = await _unitOfWork.AddressRepository.GetByIdAndUserIdAsync(request.AddressId.Value, clientId);
                if (savedAddress is null)
                {
                    return Result<Guid>.Failure(new List<Error> { new Error("Address", "Selected address was not found.", ErrorType.NotFound) });
                }

                addressLine = savedAddress.AddressLine;
                city = savedAddress.City;
                country = savedAddress.Country;
                latitude = savedAddress.Latitude;
                longitude = savedAddress.Longitude;
            }
            else
            {
                // New address
                var newAddress = request.NewAddress!;

                addressLine = newAddress.AddressLine.Trim();
                city = newAddress.City.Trim();
                country = newAddress.Country.Trim();
                latitude = newAddress.Latitude!.Value;
                longitude = newAddress.Longitude!.Value;

                if (newAddress.SaveAddress)
                {
                    savedAddress = new Address
                    {
                        UserId = clientId,

                        Title = newAddress.Title.Trim(),

                        AddressLine = addressLine,
                        City = city,
                        Country = country,

                        Latitude = latitude,
                        Longitude = longitude,

                        CreatedAt = DateTime.UtcNow
                    };

                    await _unitOfWork.AddressRepository
                        .AddAsync(savedAddress);
                }
            }
           
            // 5. Upload images using the storage service
            var serviceRequestImages = new List<ServiceRequestImage>();
            if (request.Images != null && request.Images.Any())
            {
                foreach (var image in request.Images)
                {
                    var imageUrl = await _imageStorageService.UploadImageAsync(
                        image.Content,
                        image.FileName,
                        image.ContentType,
                        ServiceRequestsFolderName,
                        cancellationToken
                    );

                    serviceRequestImages.Add(new ServiceRequestImage
                    {
                        ImageUrl = imageUrl,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            // 6. Create ServiceRequest entity
            var serviceRequest = new ServiceRequest
            {
                ClientId = clientId,
                ServiceCategoryId = request.ServiceCategoryId,
                AddressId = savedAddress?.Id,
                // Snapshot
                AddressLine = addressLine,
                City = city,
                Country = country,
                Latitude = latitude,
                Longitude = longitude,

                ProblemDescription = request.ProblemDescription.Trim(),
                PreferredDate = request.PreferredDate,
                PreferredTime = request.PreferredTime,
                RequestType = request.RequestType,
                Status = ServiceRequestStatus.PendingOffers,
                Images = serviceRequestImages,
                CreatedAt = DateTime.UtcNow
            };

            // 7. Save everything using the UnitOfWork
            await _unitOfWork.ServiceRequestRepository.AddAsync(serviceRequest);
            await _unitOfWork.SaveAsync();

            // 8. Return created request ID
            return Result<Guid>.Success(serviceRequest.Id);
        }
    }
}
