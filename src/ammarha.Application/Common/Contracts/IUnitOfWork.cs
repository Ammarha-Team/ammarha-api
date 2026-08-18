using ammarha.Domain.Entities;

namespace ammarha.Application.Common.Contracts
{
    public interface IUnitOfWork : IDisposable
    {
        ITechnicianRepository TechnicianRepository { get; }
        IProfessionRepository ProfessionRepository { get; }
        IRepository<ServiceCategory> ServiceCategoryRepository { get; }
        IAddressRepository AddressRepository { get; }
        IServiceRequestRepository ServiceRequestRepository { get; }
        IConversationRepository ConversationRepository { get; }
        IMessageRepository MessageRepository { get; }
        IRepository<Offer> OfferRepository { get; }
        IClientRepository ClientRepository { get; }
        IAdminRepository AdminRepository { get; }
        ITechnicianPortfolioRepository TechnicianPortfolioRepository { get; }

        Task SaveAsync();
    }
}
