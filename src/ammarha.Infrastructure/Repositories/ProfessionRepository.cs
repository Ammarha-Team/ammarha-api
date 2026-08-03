using ammarha.Application.Common.Contracts;
using ammarha.Domain.Entities;
using ammarha.Infrastructure.Persistence;

namespace ammarha.Infrastructure.Repositories
{
    public class ProfessionRepository : Repository<Profession>, IProfessionRepository
    {
        private readonly AmmarhaDbContext _dbContext;

        public ProfessionRepository(AmmarhaDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
