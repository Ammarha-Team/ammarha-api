using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Addresses.Queries.GetAllByUserId
{
    public record GetAllAddressesQuery : IRequest<Result<IReadOnlyList<AddressDto>>>;
}
