using ammarha.Application.Common.Results;
using ammarha.Application.Features.Admin.Queries.GetAllClients;

namespace ammarha.Application.Common.Contracts
{
    public interface IClientRepository
    {
        Task<(List<ClientListItemDto> Items, int TotalCount)> GetClientsAsync(int pageNumber, int pageSize);
    }
}
