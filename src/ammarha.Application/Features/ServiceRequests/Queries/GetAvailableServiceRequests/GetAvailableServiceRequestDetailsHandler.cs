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

        public GetAvailableServiceRequestDetailsHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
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

            var details = _unitOfWork.ServiceRequestRepository.AsQueryable()
                .Where(x => x.Id == request.Id && x.RequestType == RequestType.Public && x.Status == ServiceRequestStatus.PendingOffers)
                .Select(x => new AvailableServiceRequestDetailsDto
                {
                    RequestId = x.Id,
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

            if (details == null)
            {
                return Result<AvailableServiceRequestDetailsDto>.Failure(new List<Error>
                {
                    new Error("NotFound", "Available service request was not found.", ErrorType.NotFound)
                });
            }

            return Result<AvailableServiceRequestDetailsDto>.Success(details);
        }
    }
}
