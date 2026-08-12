using ammarha.Application.Common.Contracts;
using ammarha.Application.Features.Admin.Queries.GetAdminDashboard;
using ammarha.Domain.Enums;
using ammarha.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ammarha.Infrastructure.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AmmarhaDbContext _context;
        public AdminRepository(AmmarhaDbContext context)
        {
            _context = context;
        }
        public async Task<AdminDashboardDto> GetDashboardAsync()
        {
            var now = DateTime.UtcNow;
            var startOfToday = now.Date;
            var startOfTomorrow = startOfToday.AddDays(1);

            var startOfMonth = new DateTime(now.Year, now.Month, 1);
            var startOfNextMonth = startOfMonth.AddMonths(1);

            // Clients
            var totalClients = await _context.Users.AsNoTracking().CountAsync(x => x.Role == UserRole.Client);
            // Technicians
            var totalTechnicians = await _context.Technicians.AsNoTracking().CountAsync();
            // New Requests Today
            var newRequestsToday = await _context.ServiceRequests.AsNoTracking().CountAsync(x => x.CreatedAt >= startOfToday && x.CreatedAt < startOfTomorrow);
            // In Progress Requests
            var inProgressRequests = await _context.ServiceRequests.AsNoTracking().CountAsync(x => x.Status == ServiceRequestStatus.InProgress);
            // Completed Requests
            var completedRequests = await _context.ServiceRequests.AsNoTracking().CountAsync(x => x.Status == ServiceRequestStatus.Completed);

            return new AdminDashboardDto
            {
                TotalClients = totalClients,
                TotalTechnicians = totalTechnicians,
                NewRequestsToday = newRequestsToday,
                InProgressRequests = inProgressRequests,
                CompletedRequests = completedRequests,
                // TODO
                MonthlyRevenue = 0,
                // TODO
                PendingCommissions = 0,
                // TODO
                CustomerSatisfactionRate = 0
            };
        }
    }
}
