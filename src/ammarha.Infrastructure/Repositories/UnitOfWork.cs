using ammarha.Application.Common.Contracts;
using ammarha.Domain.Entities;
using ammarha.Infrastructure.Persistence;
using System.Transactions;

namespace ammarha.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AmmarhaDbContext _context;
        private readonly ITechnicianRepository _technicianRepository;
        private readonly IProfessionRepository _professionRepository;
        private IRepository<ServiceCategory>? _serviceCategoryRepository;
        private IAddressRepository _addressRepository;
        private IServiceRequestRepository _serviceRequestRepository;
        private IConversationRepository? _conversationRepository;
        private IMessageRepository? _messageRepository;
        private IRepository<Offer>? _offerRepository;
        private IClientRepository? _clientRepository;
        private IAdminRepository? _adminRepository;
        private ITechnicianPortfolioRepository _technicianPortfolioRepository;

        public UnitOfWork(AmmarhaDbContext context)
        {
            _context = context;
        }

        public ITechnicianRepository TechnicianRepository => _technicianRepository ?? new TechnicianRepository(_context);
        public IProfessionRepository ProfessionRepository => _professionRepository ?? new ProfessionRepository(_context);
        public IRepository<ServiceCategory> ServiceCategoryRepository => _serviceCategoryRepository ??= new Repository<ServiceCategory>(_context);
        public IAddressRepository AddressRepository => _addressRepository ?? new AddressRepository(_context);
        public IServiceRequestRepository ServiceRequestRepository => _serviceRequestRepository ??= new ServiceRequestRepository(_context);
        public IConversationRepository ConversationRepository => _conversationRepository ??= new ConversationRepository(_context);
        public IMessageRepository MessageRepository => _messageRepository ??= new MessageRepository(_context);
        public IRepository<Offer> OfferRepository => _offerRepository ??= new Repository<Offer>(_context);
        public IClientRepository ClientRepository => _clientRepository ?? new ClientRepository(_context);
        public IAdminRepository AdminRepository => _adminRepository ?? new AdminRepository(_context);
        public ITechnicianPortfolioRepository TechnicianPortfolioRepository => _technicianPortfolioRepository ?? new TechnicianPortfolioRepository(_context);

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
