using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using ammarha.Domain.Entities;
using ammarha.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ammarha.Application.Features.ServiceRequests.Queries.GetAvailableServiceRequests
{
    public class GetAvailableServiceRequestDetailsHandler : IRequestHandler<GetAvailableServiceRequestDetailsQuery, Result<AvailableServiceRequestDetailsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly IIdentityService _identityService;

        public GetAvailableServiceRequestDetailsHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IIdentityService identityService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _identityService = identityService;
        }

        public async Task<Result<AvailableServiceRequestDetailsDto>> Handle(GetAvailableServiceRequestDetailsQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(userId))
            {
                return Result<AvailableServiceRequestDetailsDto>.Failure(new List<Error>
                {
                    new Error("Unauthorized", "User is not authenticated.", ErrorType.Unauthorized)
                });
            }

            var serviceRequest = _unitOfWork.ServiceRequestRepository.AsQueryable()
                .Where(x => x.Id == request.Id && x.RequestType == RequestType.Public && x.Status == ServiceRequestStatus.PendingOffers)
                .Select(x => new
                {
                    RequestId = x.Id,
                    ClientId = x.ClientId,
                    CategoryName = x.ServiceCategory.Name,
                    ProblemDescription = x.ProblemDescription,
                    PreferredDate = x.PreferredDate,
                    PreferredTime = x.PreferredTime,
                    Address = x.Address.AddressLine + ", " + x.Address.City + ", " + x.Address.Country,
                    Latitude = x.Address.Latitude,
                    Longitude = x.Address.Longitude,
                    Images = x.Images.OrderBy(img => img.CreatedAt).Select(img => img.ImageUrl).ToList(),
                    CreatedAt = x.CreatedAt
                })
                .FirstOrDefault();

            if (serviceRequest == null)
            {
                return Result<AvailableServiceRequestDetailsDto>.Failure(new List<Error>
                {
                    new Error("NotFound", "Available service request was not found.", ErrorType.NotFound)
                });
            }

            var (clientName, clientProfilePicture) = await _identityService.GetUserDetailsAsync(serviceRequest.ClientId);
            var offersCount = _unitOfWork.OfferRepository.AsQueryable().Count(o => o.ServiceRequestId == request.Id);

            var details = new AvailableServiceRequestDetailsDto
            {
                RequestId = serviceRequest.RequestId,
                CategoryName = serviceRequest.CategoryName,
                ProblemDescription = serviceRequest.ProblemDescription,
                PreferredDate = serviceRequest.PreferredDate,
                PreferredTime = serviceRequest.PreferredTime,
                Address = serviceRequest.Address,
                Latitude = serviceRequest.Latitude,
                Longitude = serviceRequest.Longitude,
                Images = serviceRequest.Images,
                ClientName = clientName,
                ClientProfilePicture = clientProfilePicture,
                OffersCount = offersCount,
                CreatedAt = serviceRequest.CreatedAt
            };

            return Result<AvailableServiceRequestDetailsDto>.Success(details);
        }
    }
}
