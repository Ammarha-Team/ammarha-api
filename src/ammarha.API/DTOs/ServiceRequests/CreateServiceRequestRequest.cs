using ammarha.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace ammarha.API.DTOs.ServiceRequests
{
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
