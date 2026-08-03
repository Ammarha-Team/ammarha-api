using ammarha.Domain.Entities;
using ammarha.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace ammarha.Infrastructure.Persistence
{
    public class AmmarhaDbContext : IdentityDbContext<ApplicationUser>
    {
        public AmmarhaDbContext(DbContextOptions<AmmarhaDbContext> options) : base(options)
        {
        }

        public DbSet<Profession> Professions => Set<Profession>();
        public DbSet<Technician> Technicians => Set<Technician>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(AmmarhaDbContext).Assembly);

            builder.Entity<ApplicationUser>()
                .OwnsMany(u => u.RefreshTokens);
        }
    }
}
