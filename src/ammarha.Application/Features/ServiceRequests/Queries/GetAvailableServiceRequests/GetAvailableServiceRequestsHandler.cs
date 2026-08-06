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
    public class GetAvailableServiceRequestsHandler : IRequestHandler<GetAvailableServiceRequestsQuery, Result<List<AvailableServiceRequestListDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public GetAvailableServiceRequestsHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result<List<AvailableServiceRequestListDto>>> Handle(GetAvailableServiceRequestsQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(userId))
            {
                return Result<List<AvailableServiceRequestListDto>>.Failure(new List<Error>
                {
                    new Error("Unauthorized", "User is not authenticated.", ErrorType.Unauthorized)
                });
            }

            var query = _unitOfWork.ServiceRequestRepository.AsQueryable()
                .Where(x => x.RequestType == RequestType.Public && x.Status == ServiceRequestStatus.PendingOffers);

            if (request.ServiceCategoryId.HasValue && request.ServiceCategoryId.Value != Guid.Empty)
            {
                query = query.Where(x => x.ServiceCategoryId == request.ServiceCategoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var searchPattern = request.Search.Trim().ToLower();
                query = query.Where(x => x.ServiceCategory.Name.ToLower().Contains(searchPattern) 
                                         || x.ProblemDescription.ToLower().Contains(searchPattern));
            }

            var list = query
                .Select(x => new AvailableServiceRequestListDto
                {
                    RequestId = x.Id,
                    CategoryName = x.ServiceCategory.Name,
                    ProblemDescription = x.ProblemDescription.Length > 100 
                        ? x.ProblemDescription.Substring(0, 100) + "..." 
                        : x.ProblemDescription,
                    PreferredDate = x.PreferredDate,
                    PreferredTime = x.PreferredTime,
                    City = x.Address.City,
                    ThumbnailImage = x.Images.OrderBy(img => img.CreatedAt).Select(img => img.ImageUrl).FirstOrDefault(),
                    CreatedAt = x.CreatedAt
                })
                .ToList();

            return Result<List<AvailableServiceRequestListDto>>.Success(list);
        }
    }
}
