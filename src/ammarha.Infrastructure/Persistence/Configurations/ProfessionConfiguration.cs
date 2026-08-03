using ammarha.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ammarha.Infrastructure.Persistence.Configurations
{
    public class ProfessionConfiguration : IEntityTypeConfiguration<Profession>
    {
        public void Configure(EntityTypeBuilder<Profession> builder)
        {
            builder.ToTable("Professions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.HasQueryFilter(x => !x.IsDeleted);

            builder.HasData(
                new Profession
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Plumber",
                    CreatedAt = new DateTime(2026, 1, 1)
                },
                new Profession
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Electrician",
                    CreatedAt = new DateTime(2026, 1, 1)
                },
                new Profession
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "Carpenter",
                    CreatedAt = new DateTime(2026, 1, 1)
                }
            );
        }
    }
}
