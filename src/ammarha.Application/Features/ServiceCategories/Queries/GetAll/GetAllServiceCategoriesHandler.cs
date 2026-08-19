using ammarha.Application.Common.Contracts;
using ammarha.Application.Common.Results;
using MediatR;

namespace ammarha.Application.Features.ServiceCategories.Queries.GetAll
{
    public class GetAllServiceCategoriesHandler : IRequestHandler<GetAllServiceCategoriesQuery, Result<IReadOnlyList<ServiceCategoryDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAllServiceCategoriesHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<IReadOnlyList<ServiceCategoryDto>>> Handle(GetAllServiceCategoriesQuery request, CancellationToken cancellationToken)
        {
            var serviceCategories = await _unitOfWork.ServiceCategoryRepository.GetAllAsync();

            return Result<IReadOnlyList<ServiceCategoryDto>>.Success(serviceCategories.Select(sr => new ServiceCategoryDto(sr.Id, sr.Name)).ToList());
        }
    }
}
