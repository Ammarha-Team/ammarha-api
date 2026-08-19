using ammarha.API.Common.Extensions;
using ammarha.Application.Features.ServiceCategories.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ammarha.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceCategoryController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ServiceCategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => (await _mediator.Send(new GetAllServiceCategoriesQuery())).ToApiResponse();
    }
}
