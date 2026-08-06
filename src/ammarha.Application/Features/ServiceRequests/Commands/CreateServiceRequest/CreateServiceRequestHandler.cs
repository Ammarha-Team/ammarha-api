using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using ammarha.Domain.Entities;
using ammarha.Domain.Enums;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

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

            // 4. Validate that address exists and belongs to the client
            var address = await _unitOfWork.AddressRepository.GetAsync(request.AddressId);
            if (address == null)
            {
                return Result<Guid>.Failure(new List<Error> 
                { 
                    new Error("Address", "Selected address was not found.", ErrorType.NotFound) 
                });
            }

            if (address.UserId != clientId)
            {
                return Result<Guid>.Failure(new List<Error> 
                { 
                    new Error("Address", "Selected address does not belong to the logged-in client.", ErrorType.Forbidden) 
                });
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
                ProblemDescription = request.ProblemDescription.Trim(),
                AddressId = request.AddressId,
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
