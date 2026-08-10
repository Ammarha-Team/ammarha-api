using System;
using System.Collections.Generic;

namespace ammarha.Application.Features.ServiceRequests.Queries.GetServiceRequestDetails
{
    public class ServiceRequestDetailsDto
    {
        public Guid RequestId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string ProblemDescription { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateOnly PreferredDate { get; set; }
        public TimeOnly PreferredTime { get; set; }
        public string Address { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public List<string> Images { get; set; } = new List<string>();
        public ammarha.Domain.Enums.RequestType RequestType { get; set; }
<<<<<<< HEAD
=======
        public List<OfferDto> Offers { get; set; } = new List<OfferDto>();
>>>>>>> develop
        public DateTime CreatedAt { get; set; }
    }
}
