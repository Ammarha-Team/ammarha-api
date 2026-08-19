using ammarha.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ammarha.Application.Features.ServiceCategories.Queries.GetAll
{
    public record GetAllServiceCategoriesQuery : IRequest<Result<IReadOnlyList<ServiceCategoryDto>>>;
}
