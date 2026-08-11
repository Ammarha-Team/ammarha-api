using ammarha.Application.Common.Contracts;
using ammarha.Domain.Entities;
using ammarha.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ammarha.Infrastructure.Repositories
{
    public class AddressRepository : Repository<Address>, IAddressRepository
    {
        private readonly AmmarhaDbContext _dbContext;
        public AddressRepository(AmmarhaDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Address?> GetByIdAndUserIdAsync(Guid addressId, string userId)
        {
            return await _dbContext.Addresses.FirstOrDefaultAsync(x => x.Id == addressId && x.UserId == userId);
        }
    }
}
