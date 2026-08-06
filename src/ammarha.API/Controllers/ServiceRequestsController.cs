using ammarha.API.Common.Extensions;
using ammarha.Application.Features.ServiceRequests.Commands.CreateServiceRequest;
using ammarha.Application.Features.ServiceRequests.Queries.GetAvailableServiceRequests;
using ammarha.Application.Features.ServiceRequests.Queries.GetMyServiceRequests;
using ammarha.Application.Features.ServiceRequests.Queries.GetServiceRequestDetails;
using ammarha.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace ammarha.API.Controllers
{
    [Route("api/service-requests")]
    [ApiController]
    [Authorize]
    public class ServiceRequestsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ServiceRequestsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> GetMyServiceRequests([FromQuery] ServiceRequestStatus? status, [FromQuery] string? search)
        {
            var result = await _mediator.Send(new GetMyServiceRequestsQuery(status, search));
            return result.ToApiResponse();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> GetServiceRequestDetails(Guid id)
        {
            var result = await _mediator.Send(new GetServiceRequestDetailsQuery(id));
            return result.ToApiResponse();
        }

        [HttpGet("available")]
        [Authorize(Roles = "Technician")]
        public async Task<IActionResult> GetAvailableServiceRequests([FromQuery] Guid? categoryId, [FromQuery] string? search)
        {
            var result = await _mediator.Send(new GetAvailableServiceRequestsQuery(categoryId, search));
            return result.ToApiResponse();
        }

        [HttpGet("available/{id}")]
        [Authorize(Roles = "Technician")]
        public async Task<IActionResult> GetAvailableServiceRequestDetails(Guid id)
        {
            var result = await _mediator.Send(new GetAvailableServiceRequestDetailsQuery(id));
            return result.ToApiResponse();
        }

        [HttpPost]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> CreateServiceRequest([FromForm] CreateServiceRequestRequest request)
        {
            var imagesDto = new List<FileDto>();
            if (request.Images != null)
            {
                foreach (var file in request.Images)
                {
                    if (file.Length > 0)
                    {
                        using var ms = new MemoryStream();
                        await file.CopyToAsync(ms);
                        imagesDto.Add(new FileDto
                        {
                            Content = ms.ToArray(),
                            FileName = file.FileName,
                            ContentType = file.ContentType
                        });
                    }
                }
            }

            var command = new CreateServiceRequestCommand(
                request.ServiceCategoryId,
                request.ProblemDescription,
                request.AddressId,
                request.PreferredDate,
                request.PreferredTime,
                request.RequestType,
                imagesDto
            );

            var result = await _mediator.Send(command);
            return result.ToApiResponse();
        }
    }

    public class CreateServiceRequestRequest
    {
        public Guid ServiceCategoryId { get; set; }
        public string ProblemDescription { get; set; } = string.Empty;
        public Guid AddressId { get; set; }
        public DateOnly PreferredDate { get; set; }
        public TimeOnly PreferredTime { get; set; }
        public RequestType RequestType { get; set; }
        public List<IFormFile>? Images { get; set; }
    }
}
