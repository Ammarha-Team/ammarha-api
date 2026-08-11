using ammarha.Application.Common.Contracts;
using ammarha.Application.Features.Admin.Queries.GetAllServiceRequests;
using ammarha.Domain.Entities;
using ammarha.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ammarha.Infrastructure.Repositories
{
    public class ServiceRequestRepository : Repository<ServiceRequest>, IServiceRequestRepository
    {
        private readonly AmmarhaDbContext _context;
        public ServiceRequestRepository(AmmarhaDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<AdminServiceRequestDto>> GetAdminRequestsAsync(int pageNumber, int pageSize)
        {
            var query =
                from request in _context.ServiceRequests.AsNoTracking()

                join client in _context.Users
                    on request.ClientId equals client.Id

                join technician in _context.Users
                    on request.Technician!.UserId equals technician.Id
                    into technicianGroup

                from technician in technicianGroup.DefaultIfEmpty()

                orderby request.CreatedAt descending

                select new AdminServiceRequestDto
                {
                    Id = request.Id,
                    ClientName = client.FullName,
                    PictureUrl = client.ProfilePictureUrl,
                    TechnicianName = technician != null
                        ? technician.FullName
                        : null,
                    ServiceName = request.ServiceCategory.Name,
                    Price = request.Offers
                        .Where(o => o.IsAccepted)
                        .Select(o => (decimal?)o.Price)
                        .FirstOrDefault(),
                    Status = request.Status.ToString(),
                    PreferredDate = request.PreferredDate,
                    PreferredTime = request.PreferredTime
                };

            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetAdminRequestsCountAsync()
        {
            return await _context.ServiceRequests.CountAsync();
        }
    }
}
