using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Technicians.Queries.GetFeaturedTechnicians
{
    public class GetFeaturedTechniciansHandler : IRequestHandler<GetFeaturedTechniciansQuery, Result<IEnumerable<FeaturedTechnicianDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetFeaturedTechniciansHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<IEnumerable<FeaturedTechnicianDto>>> Handle(GetFeaturedTechniciansQuery request, CancellationToken cancellationToken)
        {
            var technicians = await _unitOfWork.TechnicianRepository.GetFeaturedTechniciansAsync(request.Count);

            return Result<IEnumerable<FeaturedTechnicianDto>>.Success(technicians);
        }
    }
}
