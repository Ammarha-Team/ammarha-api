using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Addresses.Queries.GetAllByUserId
{
    public class GetAllAddressesHandler : IRequestHandler<GetAllAddressesQuery, Result<IReadOnlyList<AddressDto>>>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IUnitOfWork _unitOfWork;
        public GetAllAddressesHandler(ICurrentUserService currentUserService, IUnitOfWork unitOfWork)
        {
            _currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<IReadOnlyList<AddressDto>>> Handle(GetAllAddressesQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (string.IsNullOrWhiteSpace(userId))
                return Result<IReadOnlyList<AddressDto>>.Failure(new List<Error> { new Error("Unauthorized", "User is not authorized.", ErrorType.Unauthorized) });

            var addresses = await _unitOfWork.AddressRepository.GetAllByUserIdAsync(userId);

            return Result<IReadOnlyList<AddressDto>>.Success(addresses);
        }
    }
}
