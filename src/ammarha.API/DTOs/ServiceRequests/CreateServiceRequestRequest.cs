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
        public DateOnly PreferredDate { get; set; }
        public TimeOnly PreferredTime { get; set; }
        public RequestType RequestType { get; set; }
        // Existing saved address
        public Guid? AddressId { get; set; }
        // New address fields
        public string? AddressTitle { get; set; }
        public string? AddressLine { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool SaveAddress { get; set; }
        public List<IFormFile>? Images { get; set; }
    }
}
