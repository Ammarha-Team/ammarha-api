using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Admin.Queries.GetTechnicianDetails
{
    public class GetTechnicianDetailsHandler : IRequestHandler<GetTechnicianDetailsQuery, Result<TechnicianDetailsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetTechnicianDetailsHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<TechnicianDetailsDto>> Handle(GetTechnicianDetailsQuery request, CancellationToken cancellationToken)
        {
            var technician = await _unitOfWork.TechnicianRepository.GetTechnicianDetailsAsync(request.TechnicianId);

            if (technician is null)
                return Result<TechnicianDetailsDto>.Failure(new List<Error> { new Error("Technician.NotFound", "Technician not found.", ErrorType.NotFound) });

            return Result<TechnicianDetailsDto>.Success(technician);
        }
    }
}
