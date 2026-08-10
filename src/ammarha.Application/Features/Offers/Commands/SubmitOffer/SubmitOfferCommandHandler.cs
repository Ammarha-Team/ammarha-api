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

namespace ammarha.Application.Features.Offers.Commands.SubmitOffer
{
    public class SubmitOfferCommandHandler : IRequestHandler<SubmitOfferCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly IValidator<SubmitOfferCommand> _validator;

        public SubmitOfferCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IValidator<SubmitOfferCommand> validator)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _validator = validator;
        }

        public async Task<Result<Guid>> Handle(SubmitOfferCommand request, CancellationToken cancellationToken)
        {
            // 1. Validate the command input
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .Select(x => new Error(x.PropertyName, x.ErrorMessage, ErrorType.Validation))
                    .ToList();
                return Result<Guid>.Failure(errors);
            }

            // 2. Identify the logged-in technician
            var userId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(userId))
            {
                return Result<Guid>.Failure(new List<Error>
                {
                    new Error("Unauthorized", "User is not authenticated.", ErrorType.Unauthorized)
                });
            }

            var technician = _unitOfWork.TechnicianRepository.AsQueryable()
                .FirstOrDefault(t => t.UserId == userId);

            if (technician == null)
            {
                return Result<Guid>.Failure(new List<Error>
                {
                    new Error("Forbidden", "Only registered technicians can submit offers.", ErrorType.Forbidden)
                });
            }

            // 3. Find the target service request
            var serviceRequest = await _unitOfWork.ServiceRequestRepository.GetAsync(request.ServiceRequestId);
            if (serviceRequest == null)
            {
                return Result<Guid>.Failure(new List<Error>
                {
                    new Error("NotFound", "Service request was not found.", ErrorType.NotFound)
                });
            }

            // 4. Verify request is public and open for offers
            if (serviceRequest.RequestType != RequestType.Public || serviceRequest.Status != ServiceRequestStatus.PendingOffers)
            {
                return Result<Guid>.Failure(new List<Error>
                {
                    new Error("ServiceRequest", "This service request is not open for offers.", ErrorType.Validation)
                });
            }

            // 5. Ensure the technician hasn't already submitted an offer
            var offerExists = _unitOfWork.OfferRepository.AsQueryable()
                .Any(o => o.ServiceRequestId == request.ServiceRequestId && o.TechnicianId == technician.Id);

            if (offerExists)
            {
                return Result<Guid>.Failure(new List<Error>
                {
                    new Error("Offer", "You have already submitted an offer for this service request.", ErrorType.Validation)
                });
            }

            // 6. Create the Offer entity
            var offer = new Offer
            {
                ServiceRequestId = request.ServiceRequestId,
                TechnicianId = technician.Id,
                Price = request.Price,
                DurationInMinutes = request.DurationInMinutes,
                Notes = request.Notes.Trim(),
                IsAccepted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.OfferRepository.AddAsync(offer);
            await _unitOfWork.SaveAsync();

            return Result<Guid>.Success(offer.Id);
        }
    }
}
