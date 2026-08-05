using ammarha.Application.Features.Technicians.Queries.GetFeaturedTechnicians;
using ammarha.Domain.Entities;

namespace ammarha.Application.Common.Contracts
{
    public interface ITechnicianRepository : IRepository<Technician>
    {
        Task<List<FeaturedTechnicianDto>> GetFeaturedTechniciansAsync(int count);
    }
}
