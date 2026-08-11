using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Admin.Queries.GetAllServiceRequests
{
    public class GetServiceRequestsHandler : IRequestHandler<GetServiceRequestsQuery, Result<PaginatedResult<AdminServiceRequestDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetServiceRequestsHandler(IUnitOfWork unitOfWork, IUserService userService)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<PaginatedResult<AdminServiceRequestDto>>> Handle(GetServiceRequestsQuery request, CancellationToken cancellationToken)
        {
            var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;

            var pageSize = request.PageSize < 1 ? 10 : Math.Min(request.PageSize, 100);

            var totalCount = await _unitOfWork.ServiceRequestRepository.GetAdminRequestsCountAsync();

            var items =await _unitOfWork.ServiceRequestRepository.GetAdminRequestsAsync(pageNumber,pageSize);

            var result = new PaginatedResult<AdminServiceRequestDto>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return Result<PaginatedResult<AdminServiceRequestDto>>.Success(result);
        }
    }
}
