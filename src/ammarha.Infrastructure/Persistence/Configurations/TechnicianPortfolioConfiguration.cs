using ammarha.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ammarha.Infrastructure.Persistence.Configurations
{
    public class TechnicianPortfolioConfiguration : IEntityTypeConfiguration<TechnicianPortfolio>
    {
        public void Configure(EntityTypeBuilder<TechnicianPortfolio> builder)
        {
            builder.ToTable("TechnicianPortfolios");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Technician)
                   .WithMany(x => x.Portfolio)
                   .HasForeignKey(x => x.TechnicianId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
