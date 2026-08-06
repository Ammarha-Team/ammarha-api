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

namespace ammarha.Application.Features.ServiceRequests.Queries.GetMyServiceRequests
{
    public class GetMyServiceRequestsHandler : IRequestHandler<GetMyServiceRequestsQuery, Result<List<ServiceRequestListDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public GetMyServiceRequestsHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result<List<ServiceRequestListDto>>> Handle(GetMyServiceRequestsQuery request, CancellationToken cancellationToken)
        {
            var clientId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(clientId))
            {
                return Result<List<ServiceRequestListDto>>.Failure(new List<Error>
                {
                    new Error("Unauthorized", "User is not authenticated.", ErrorType.Unauthorized)
                });
            }

            var query = _unitOfWork.ServiceRequestRepository.AsQueryable()
                .Where(x => x.ClientId == clientId);

            if (request.Status.HasValue)
            {
                query = query.Where(x => x.Status == request.Status.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var searchPattern = request.Search.Trim().ToLower();
                query = query.Where(x => x.ServiceCategory.Name.ToLower().Contains(searchPattern));
            }

            var list = query
                .Select(x => new ServiceRequestListDto
                {
                    RequestId = x.Id,
                    CategoryName = x.ServiceCategory.Name,
                    ProblemDescription = x.ProblemDescription.Length > 100 
                        ? x.ProblemDescription.Substring(0, 100) + "..." 
                        : x.ProblemDescription,
                    Status = x.Status.ToString(),
                    PreferredDate = x.PreferredDate,
                    PreferredTime = x.PreferredTime,
                    CreatedAt = x.CreatedAt,
                    RequestType = x.RequestType,
                    ThumbnailImage = x.Images.OrderBy(img => img.CreatedAt).Select(img => img.ImageUrl).FirstOrDefault()
                })
                .ToList();

            return Result<List<ServiceRequestListDto>>.Success(list);
        }
    }
}
