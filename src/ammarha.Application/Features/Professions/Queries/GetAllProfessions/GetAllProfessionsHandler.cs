using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.Professions.Queries.GetAllProfessions
{
    public class GetAllProfessionsHandler : IRequestHandler<GetAllProfessionsQuery, Result<List<ProfessionDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllProfessionsHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<List<ProfessionDto>>> Handle(GetAllProfessionsQuery request, CancellationToken cancellationToken)
        {
            var professions = (await _unitOfWork.ProfessionRepository.GetAllAsync())
                .Select(p => new ProfessionDto
                {
                    Id = p.Id,
                    Name = p.Name
                }).ToList();
            return Result<List<ProfessionDto>>.Success(professions);
        }
    }
}
