using ammarha.Application.Common.Contracts;
using ammarha.Domain.Entities;
using ammarha.Infrastructure.Persistence;

namespace ammarha.Infrastructure.Repositories
{
    public class TechnicianRepository : Repository<Technician>, ITechnicianRepository
    {
        private readonly AmmarhaDbContext _context;

        public TechnicianRepository(AmmarhaDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
