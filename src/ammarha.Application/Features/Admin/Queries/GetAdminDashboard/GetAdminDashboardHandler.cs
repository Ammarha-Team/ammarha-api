using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Admin.Queries.GetAdminDashboard
{
    public class GetAdminDashboardHandler : IRequestHandler<GetAdminDashboardQuery, Result<AdminDashboardDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAdminDashboardHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<AdminDashboardDto>> Handle(GetAdminDashboardQuery request, CancellationToken cancellationToken)
        {
            return Result<AdminDashboardDto>.Success(await _unitOfWork.AdminRepository.GetDashboardAsync());
        }
    }
}
