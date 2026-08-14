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
        public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
        public DbSet<ServiceRequestImage> ServiceRequestImages => Set<ServiceRequestImage>();
        public DbSet<Conversation> Conversations => Set<Conversation>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<Offer> Offers => Set<Offer>();
        public DbSet<TechnicianPortfolio> TechnicianPortfolios => Set<TechnicianPortfolio>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(AmmarhaDbContext).Assembly);

            builder.Entity<ApplicationUser>()
                .OwnsMany(u => u.RefreshTokens);
        }
    }
}
