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
        private IRepository<Address>? _addressRepository;
        private IRepository<ServiceRequest>? _serviceRequestRepository;
        private IConversationRepository? _conversationRepository;
        private IMessageRepository? _messageRepository;
        private IRepository<Offer>? _offerRepository;

        public UnitOfWork(AmmarhaDbContext context)
        {
            _context = context;
        }

        public ITechnicianRepository TechnicianRepository => _technicianRepository ?? new TechnicianRepository(_context);
        public IProfessionRepository ProfessionRepository => _professionRepository ?? new ProfessionRepository(_context);
        public IRepository<ServiceCategory> ServiceCategoryRepository => _serviceCategoryRepository ??= new Repository<ServiceCategory>(_context);
        public IRepository<Address> AddressRepository => _addressRepository ??= new Repository<Address>(_context);
        public IRepository<ServiceRequest> ServiceRequestRepository => _serviceRequestRepository ??= new Repository<ServiceRequest>(_context);
        public IConversationRepository ConversationRepository => _conversationRepository ??= new ConversationRepository(_context);
        public IMessageRepository MessageRepository => _messageRepository ??= new MessageRepository(_context);
        public IRepository<Offer> OfferRepository => _offerRepository ??= new Repository<Offer>(_context);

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
