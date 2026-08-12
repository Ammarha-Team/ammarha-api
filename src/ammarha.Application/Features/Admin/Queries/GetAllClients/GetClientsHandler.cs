using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Admin.Queries.GetAllClients
{
    public class GetClientsHandler : IRequestHandler<GetClientsQuery, Result<PaginatedResult<ClientListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetClientsHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<PaginatedResult<ClientListItemDto>>> Handle(GetClientsQuery request, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _unitOfWork.ClientRepository.GetClientsAsync(request.PageNumber, request.PageSize);

            var result = new PaginatedResult<ClientListItemDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };

            return Result<PaginatedResult<ClientListItemDto>>.Success(result);
        }
    }
}
