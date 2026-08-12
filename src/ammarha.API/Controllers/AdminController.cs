using ammarha.API.Common.Extensions;
using ammarha.Application.Features.Admin.Commands.ActivateAccount;
using ammarha.Application.Features.Admin.Commands.SuspendAccount;
using ammarha.Application.Features.Admin.Queries.GetAdminDashboard;
using ammarha.Application.Features.Admin.Queries.GetAllClients;
using ammarha.Application.Features.Admin.Queries.GetAllServiceRequests;
using ammarha.Application.Features.Admin.Queries.GetAllTechnicians;
using ammarha.Application.Features.Admin.Queries.GetTechnicianDetails;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ammarha.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AdminController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
            => (await _mediator.Send(new GetAdminDashboardQuery())).ToApiResponse();

        [HttpGet("technicians")]
        public async Task<IActionResult> GetTechnicians([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 7)
            => (await _mediator.Send(new GetTechniciansQuery(pageNumber, pageSize))).ToApiResponse();

        [HttpPut("users/{userId}/activate")]
        public async Task<IActionResult> ActivateAccount([FromRoute] string userId)
            => (await _mediator.Send(new ActivateAccountCommand(userId))).ToApiResponse();

        [HttpPut("users/{userId}/suspend")]
        public async Task<IActionResult> SuspendAccount([FromRoute] string userId)
            => (await _mediator.Send(new SuspendAccountCommand(userId))).ToApiResponse();

        [HttpGet("technicians/{id}")]
        public async Task<IActionResult> GetTechnician([FromRoute] Guid id)
            => (await _mediator.Send(new GetTechnicianDetailsQuery(id))).ToApiResponse();

        [HttpGet("service-requests")]
        public async Task<IActionResult> GetServiceRequests([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 8)
            => (await _mediator.Send(new GetServiceRequestsQuery(pageNumber, pageSize))).ToApiResponse();

        [HttpGet("clients")]
        public async Task<IActionResult> GetClients([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 6)
            => (await _mediator.Send(new GetClientsQuery(pageNumber, pageSize))).ToApiResponse();
    }
}
