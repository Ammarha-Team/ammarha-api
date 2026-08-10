using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Admin.Queries.GetAllTechnicians
{
    public class GetTechniciansHandler : IRequestHandler<GetTechniciansQuery, Result<PaginatedResult<TechnicianListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetTechniciansHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<PaginatedResult<TechnicianListItemDto>>> Handle(GetTechniciansQuery request, CancellationToken cancellationToken)
        {
            var (technicians, totalCount) = await _unitOfWork.TechnicianRepository.GetTechniciansAsync(request.PageNumber, request.PageSize);

            var result = new PaginatedResult<TechnicianListItemDto>
            {
                Items = technicians,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
            return Result<PaginatedResult<TechnicianListItemDto>>.Success(result);
        }
    }
}
