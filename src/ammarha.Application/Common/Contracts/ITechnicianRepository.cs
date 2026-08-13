using ammarha.Application.Features.Admin.Queries.GetAllTechnicians;
using ammarha.Application.Features.Admin.Queries.GetTechnicianDetails;
using ammarha.Application.Features.Technicians.Queries.GetFeaturedTechnicians;
using ammarha.Application.Features.Technicians.Queries.GetTechnicianProfile;
using ammarha.Domain.Entities;

namespace ammarha.Application.Common.Contracts
{
    public interface ITechnicianRepository : IRepository<Technician>
    {
        Task<List<FeaturedTechnicianDto>> GetFeaturedTechniciansAsync(int count);
        Task<(List<TechnicianListItemDto> Items, int TotalCount)> GetTechniciansAsync(int pageNumber, int pageSize);
        Task<TechnicianDetailsDto?> GetTechnicianDetailsAsync(Guid technicianId);
        Task<TechnicianProfileDto?> GetMyProfileAsync(string userId);
        Task<Technician?> GetByUserIdAsync(string userId);
    }
}
