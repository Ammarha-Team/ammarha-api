using ammarha.Application.Common.Contracts;
using ammarha.Application.Features.Admin.Queries.GetAllTechnicians;
using ammarha.Application.Features.Technicians.Queries.GetFeaturedTechnicians;
using ammarha.Domain.Entities;
using ammarha.Domain.Enums;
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
                    ProfilePictureUrl = user.ProfilePictureUrl,
                    Location = user.Location,
                    Profession = profession.Name,
                    Rating = technician.Rating,
                    YearsOfExperience = technician.YearsOfExperience
                }
            ).Take(count).ToListAsync();
        }

        public async Task<(List<TechnicianListItemDto> Items, int TotalCount)> GetTechniciansAsync(int pageNumber, int pageSize)
        {
            var completedRequests =
                _context.ServiceRequests
                    .Where(x =>
                        x.TechnicianId.HasValue &&
                        x.Status == ServiceRequestStatus.Completed)
                    .GroupBy(x => x.TechnicianId!.Value)
                    .Select(x => new
                    {
                        TechnicianId = x.Key,
                        Count = x.Count()
                    });

            var query =
                from technician in _context.Technicians

                join user in _context.Users
                    on technician.UserId equals user.Id

                join profession in _context.Professions
                    on technician.ProfessionId equals profession.Id

                select new TechnicianListItemDto
                {
                    Id = technician.Id,
                    UserId = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    ProfilePictureUrl = user.ProfilePictureUrl,
                    Location = user.Location,
                    PhoneNumber = user.PhoneNumber,
                    ProfessionName = profession.Name,
                    Rating = technician.Rating,
                    YearsOfExperience = technician.YearsOfExperience,
                    AccountStatus = user.AccountStatus.ToString(),
                    CompletedRequestsCount =
                        completedRequests
                            .Where(x => x.TechnicianId == technician.Id)
                            .Select(x => x.Count)
                            .FirstOrDefault()
                };

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.Rating)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
