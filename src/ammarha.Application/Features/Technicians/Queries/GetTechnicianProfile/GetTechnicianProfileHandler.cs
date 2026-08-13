using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Interfaces;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Technicians.Queries.GetTechnicianProfile
{
    public class GetTechnicianProfileHandler : IRequestHandler<GetTechnicianProfileQuery, Result<TechnicianProfileDto>>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IUnitOfWork _unitOfWork;
        public GetTechnicianProfileHandler(ICurrentUserService currentUserService, IUnitOfWork unitOfWork)
        {
            _currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<TechnicianProfileDto>> Handle(GetTechnicianProfileQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (string.IsNullOrWhiteSpace(userId))
                return Result<TechnicianProfileDto>.Failure(new List<Error> { new Error("Unauthorized", "User is not authenticated.", ErrorType.Unauthorized) });

            var profile = await _unitOfWork.TechnicianRepository.GetMyProfileAsync(userId);

            if (profile is null)
                return Result<TechnicianProfileDto>.Failure(new List<Error> { new Error("NotFound", "Technician profile not found", ErrorType.NotFound) });

            return Result<TechnicianProfileDto>.Success(profile);
        }
    }
}
