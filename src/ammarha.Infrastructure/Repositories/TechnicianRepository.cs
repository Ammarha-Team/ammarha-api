using ammarha.Application.Common.Contracts;
using ammarha.Application.Features.Technicians.Queries.GetFeaturedTechnicians;
using ammarha.Domain.Entities;
using ammarha.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ammarha.Infrastructure.Repositories
{
    public class TechnicianRepository : Repository<Technician>, ITechnicianRepository
    {
        private readonly AmmarhaDbContext _context;

        public TechnicianRepository(AmmarhaDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<FeaturedTechnicianDto>>GetFeaturedTechniciansAsync(int count)
        {
            return await
            (
                from technician in _context.Technicians

                join user in _context.Users
                    on technician.UserId equals user.Id

                join profession in _context.Professions
                    on technician.ProfessionId equals profession.Id

                orderby technician.Rating descending,
                        technician.YearsOfExperience descending

                select new FeaturedTechnicianDto
                {
                    Id = technician.Id,
                    UserId = technician.UserId,
                    FullName = user.FullName,
                    Profession = profession.Name,
                    Rating = technician.Rating,
                    YearsOfExperience = technician.YearsOfExperience
                }
            ).Take(count).ToListAsync();
        }
    }
}
