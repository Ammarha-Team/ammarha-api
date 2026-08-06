using ammarha.Domain.Entities;

namespace ammarha.Application.Common.Contracts
{
    public interface IUnitOfWork : IDisposable
    {
        ITechnicianRepository TechnicianRepository { get; }
        IProfessionRepository ProfessionRepository { get; }
        IRepository<ServiceCategory> ServiceCategoryRepository { get; }
        IRepository<Address> AddressRepository { get; }
        IRepository<ServiceRequest> ServiceRequestRepository { get; }
        IConversationRepository ConversationRepository { get; }
        IMessageRepository MessageRepository { get; }

        Task SaveAsync();
    }
}
