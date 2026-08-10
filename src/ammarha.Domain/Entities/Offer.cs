using ammarha.Domain.Common;
using System;

namespace ammarha.Domain.Entities
{
    public class Offer : BaseEntity
    {
        public Guid ServiceRequestId { get; set; }
        public ServiceRequest ServiceRequest { get; set; } = null!;

        public Guid TechnicianId { get; set; }
        public Technician Technician { get; set; } = null!;

        public decimal Price { get; set; }
        public int DurationInMinutes { get; set; }
        public string Notes { get; set; } = string.Empty;
        public bool IsAccepted { get; set; } = false;
    }
}
