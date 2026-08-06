using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using ammarha.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ammarha.Application.Features.ServiceRequests.Queries.GetServiceRequestDetails
{
    public class GetServiceRequestDetailsHandler : IRequestHandler<GetServiceRequestDetailsQuery, Result<ServiceRequestDetailsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public GetServiceRequestDetailsHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result<ServiceRequestDetailsDto>> Handle(GetServiceRequestDetailsQuery request, CancellationToken cancellationToken)
        {
            var clientId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(clientId))
            {
                return Result<ServiceRequestDetailsDto>.Failure(new List<Error>
                {
                    new Error("Unauthorized", "User is not authenticated.", ErrorType.Unauthorized)
                });
            }

            var details = _unitOfWork.ServiceRequestRepository.AsQueryable()
                .Where(x => x.Id == request.Id && x.ClientId == clientId)
                .Select(x => new ServiceRequestDetailsDto
                {
                    RequestId = x.Id,
                    CategoryName = x.ServiceCategory.Name,
                    ProblemDescription = x.ProblemDescription,
                    Status = x.Status.ToString(),
                    PreferredDate = x.PreferredDate,
                    PreferredTime = x.PreferredTime,
                    Address = x.Address.AddressLine + ", " + x.Address.City + ", " + x.Address.Country,
                    Latitude = x.Address.Latitude,
                    Longitude = x.Address.Longitude,
                    Images = x.Images.OrderBy(img => img.CreatedAt).Select(img => img.ImageUrl).ToList(),
                    RequestType = x.RequestType,
                    CreatedAt = x.CreatedAt
                })
                .FirstOrDefault();

            if (details == null)
            {
                return Result<ServiceRequestDetailsDto>.Failure(new List<Error>
                {
                    new Error("NotFound", "Service request was not found.", ErrorType.NotFound)
                });
            }

            return Result<ServiceRequestDetailsDto>.Success(details);
        }
    }
}
