using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Results;
using ammarha.Application.Features.Admin.Queries.GetAllClients;
using ammarha.Domain.Enums;
using ammarha.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ammarha.Infrastructure.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly AmmarhaDbContext _context;
        public ClientRepository(AmmarhaDbContext context)
        {
            _context = context;
        }
        public async Task<(List<ClientListItemDto> Items, int TotalCount)> GetClientsAsync(int pageNumber, int pageSize)
        {
            var query = _context.Users.AsNoTracking().Where(x => x.Role == UserRole.Client);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new ClientListItemDto
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    ProfilePictureUrl = x.ProfilePictureUrl,
                    Email = x.Email,
                    Location = x.Location,
                    PhoneNumber = x.PhoneNumber,
                    AccountStatus = x.AccountStatus.ToString(),
                    ServiceRequestsCount = _context.ServiceRequests
                        .Count(r => r.ClientId == x.Id)
                })
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
