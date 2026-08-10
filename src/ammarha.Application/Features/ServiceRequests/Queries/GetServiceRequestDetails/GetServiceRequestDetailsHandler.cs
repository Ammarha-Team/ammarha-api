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
        private readonly IIdentityService _identityService;

        public GetServiceRequestDetailsHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IIdentityService identityService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _identityService = identityService;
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

            var offersList = _unitOfWork.OfferRepository.AsQueryable()
                .Where(o => o.ServiceRequestId == request.Id)
                .Select(o => new
                {
                    OfferId = o.Id,
                    TechnicianId = o.TechnicianId,
                    Rating = o.Technician.Rating,
                    YearsOfExperience = o.Technician.YearsOfExperience,
                    ProfessionName = o.Technician.Profession.Name,
                    Notes = o.Notes,
                    Price = o.Price,
                    DurationInMinutes = o.DurationInMinutes,
                    CreatedAt = o.CreatedAt,
                    TechnicianUserId = o.Technician.UserId
                })
                .ToList();

            var offersDtoList = new List<OfferDto>();
            foreach (var o in offersList)
            {
                var (fullName, profilePicture) = await _identityService.GetUserDetailsAsync(o.TechnicianUserId);
                offersDtoList.Add(new OfferDto
                {
                    OfferId = o.OfferId,
                    TechnicianId = o.TechnicianId,
                    TechnicianName = fullName,
                    TechnicianProfilePicture = profilePicture,
                    Rating = o.Rating,
                    YearsOfExperience = o.YearsOfExperience,
                    ProfessionName = o.ProfessionName,
                    Notes = o.Notes,
                    Price = o.Price,
                    DurationInMinutes = o.DurationInMinutes,
                    CreatedAt = o.CreatedAt
                });
            }

            details.Offers = offersDtoList;

            return Result<ServiceRequestDetailsDto>.Success(details);
        }
    }
}
