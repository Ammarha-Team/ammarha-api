using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Admin.Queries.GetAllClients
{
    public record GetClientsQuery(int PageNumber = 1, int PageSize = 6) : IRequest<Result<PaginatedResult<ClientListItemDto>>>;
}
