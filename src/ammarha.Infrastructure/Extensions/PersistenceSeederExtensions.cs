using ammarha.Domain.Entities;
using ammarha.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace ammarha.Infrastructure.Extensions
{
    public static class PersistenceSeederExtensions
    {
        public static async Task SeedDatabaseAsync(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AmmarhaDbContext>();

            // Seed Service Categories
            if (!await context.ServiceCategories.AnyAsync())
            {
                var categories = new List<ServiceCategory>
                {
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        Name = "Plumbing",
                        Description = "Water pipes, leaks, faucets and plumbing repairs."
                    },
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        Name = "Electrical",
                        Description = "Electrical installations, wiring and repairs."
                    },
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        Name = "Air Conditioning",
                        Description = "AC installation, maintenance and repair."
                    },
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        Name = "Carpentry",
                        Description = "Furniture, doors, cabinets and woodwork."
                    },
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        Name = "Painting",
                        Description = "Interior and exterior painting services."
                    }
                };

                await context.ServiceCategories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }
        }
    }
}
