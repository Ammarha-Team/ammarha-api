using ammarha.Application.Common.Contracts;
using ammarha.Infrastructure.Persistence;
using System.Transactions;

namespace ammarha.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AmmarhaDbContext _context;
        private readonly ITechnicianRepository _technicianRepository;
        private readonly IProfessionRepository _professionRepository;

        public UnitOfWork(AmmarhaDbContext context)
        {
            _context = context;
        }

        public ITechnicianRepository TechnicianRepository => _technicianRepository ?? new TechnicianRepository(_context);
        public IProfessionRepository ProfessionRepository => _professionRepository ?? new ProfessionRepository(_context);

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }

        public async Task SaveAsync()
        {
            //var username = _httpContextAccessor.HttpContext.User.FindFirst(CustomClaimTypes.Uid)?.Value;

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _context.SaveChangesAsync();

            scope.Complete();
        }
    }
}
