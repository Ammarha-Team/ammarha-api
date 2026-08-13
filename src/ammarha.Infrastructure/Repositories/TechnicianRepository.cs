using ammarha.Application.Common.Contracts;
using ammarha.Application.Features.Admin.Queries.GetAllTechnicians;
using ammarha.Application.Features.Admin.Queries.GetTechnicianDetails;
using ammarha.Application.Features.Technicians.Queries.GetFeaturedTechnicians;
using ammarha.Application.Features.Technicians.Queries.GetTechnicianProfile;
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

        public async Task<TechnicianDetailsDto?> GetTechnicianDetailsAsync(Guid technicianId)
        {
            var technician = await
                (from t in _context.Technicians

                 join user in _context.Users
                     on t.UserId equals user.Id

                 join profession in _context.Professions
                     on t.ProfessionId equals profession.Id

                 where t.Id == technicianId

                 select new TechnicianDetailsDto
                 {
                     Id = t.Id,
                     UserId = user.Id,
                     FullName = user.FullName,
                     Email = user.Email!,
                     PhoneNumber = user.PhoneNumber,
                     ProfilePictureUrl = user.ProfilePictureUrl,
                     Location = user.Location,
                     ProfessionName = profession.Name,
                     Rating = t.Rating,
                     YearsOfExperience = t.YearsOfExperience,

                     TotalRequests =
                         _context.ServiceRequests
                         .Count(x => x.TechnicianId == t.Id),
                     CompletedRequests =
                         _context.ServiceRequests
                         .Count(x =>
                             x.TechnicianId == t.Id &&
                             x.Status == ServiceRequestStatus.Completed),

                     //RatingsCount =
                     //    _context.Reviews
                     //    .Count(x => x.TechnicianId == t.Id),

                     //AverageRating =
                     //    _context.Reviews
                     //    .Where(x => x.TechnicianId == t.Id)
                     //    .Average(x => (double?)x.Rating) ?? 0
                 })
                .FirstOrDefaultAsync();

            if (technician == null)
                return null;

            technician.RecentRequests =
                await _context.ServiceRequests
                .Where(x => x.TechnicianId == technician.Id)
                .OrderByDescending(x => x.CreatedAt)
                .Take(4)
                .Select(x => new RecentRequestDto
                {
                    Id = x.Id,
                    ProblemDescription = x.ProblemDescription,
                    RequestType = x.RequestType,
                    Status = x.Status,
                    PreferredDate = x.PreferredDate,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();

            return technician;
        }

        public async Task<TechnicianProfileDto?> GetMyProfileAsync(string userId)
        {
            return await (
                from technician in _context.Technicians

                join user in _context.Users
                    on technician.UserId equals user.Id

                join profession in _context.Professions
                    on technician.ProfessionId equals profession.Id

                where technician.UserId == userId
                      && !technician.IsDeleted

                select new TechnicianProfileDto
                {
                    Id = technician.Id,
                    FullName = user.FullName,
                    ProfilePictureUrl = user.ProfilePictureUrl,
                    Profession = profession.Name,
                    Rating = technician.Rating,
                    YearsOfExperience = technician.YearsOfExperience,
                    Location = user.Location,
                    PhoneNumber = user.PhoneNumber,
                    Email = user.Email,
                    Bio = technician.Bio,
                    CompletedTasksCount = _context.ServiceRequests.Count(request =>
                                            request.TechnicianId == technician.Id &&
                                            request.Status == ServiceRequestStatus.Completed),

                    Portfolio = technician.Portfolio
                                    .Where(p => !p.IsDeleted)
                                    .Select(p => new PortfolioItemDto
                                    {
                                        Id = p.Id,
                                        ImageUrl = p.ImageUrl,
                                        Title = p.Title,
                                        Description = p.Description
                                    })
                                    .ToList()
                }).FirstOrDefaultAsync();
        }

        public async Task<Technician?> GetByUserIdAsync(string userId)
        {
            return await _context.Technicians.FirstOrDefaultAsync(t => t.UserId == userId);
        }
    }
}
