using ammarha.Application.Features.Addresses.Queries.GetAllByUserId;
using ammarha.Domain.Entities;

namespace ammarha.Application.Common.Contracts
{
    public interface IAddressRepository : IRepository<Address>
    {
        Task<Address?> GetByIdAndUserIdAsync(Guid addressId, string userId);
        Task<IReadOnlyList<AddressDto>> GetAllByUserIdAsync(string userId);
    }
}
