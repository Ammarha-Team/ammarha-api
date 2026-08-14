using ammarha.Application.Common.Contracts;
using ammarha.Domain.Entities;
using ammarha.Infrastructure.Persistence;

namespace ammarha.Infrastructure.Repositories
{
    public class TechnicianPortfolioRepository : Repository<TechnicianPortfolio>, ITechnicianPortfolioRepository
    {
        private readonly AmmarhaDbContext _context;
        public TechnicianPortfolioRepository(AmmarhaDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
