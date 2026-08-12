using ammarha.Application.Features.Admin.Queries.GetAdminDashboard;

namespace ammarha.Application.Common.Contracts
{
    public interface IAdminRepository
    {
        Task<AdminDashboardDto> GetDashboardAsync();
    }
}
