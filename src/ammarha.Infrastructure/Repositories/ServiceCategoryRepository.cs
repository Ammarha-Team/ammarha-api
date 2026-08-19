using ammarha.Application.Common.Contracts;
using ammarha.Domain.Entities;
using ammarha.Infrastructure.Persistence;

namespace ammarha.Infrastructure.Repositories
{
    public class ServiceCategoryRepository : Repository<ServiceCategory>, IServiceCategoryRepository
    {
        private readonly AmmarhaDbContext _context;
        public ServiceCategoryRepository(AmmarhaDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
