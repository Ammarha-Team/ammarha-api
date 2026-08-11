using ammarha.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ammarha.Infrastructure.Persistence.Configurations
{
    public class OfferConfiguration : IEntityTypeConfiguration<Offer>
    {
        public void Configure(EntityTypeBuilder<Offer> builder)
        {
            builder.ToTable("Offers");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Notes)
                   .HasMaxLength(1000);

            builder.Property(x => x.Price)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(x => x.DurationInMinutes)
                   .IsRequired();

            builder.HasOne(x => x.ServiceRequest)
                   .WithMany(x => x.Offers)
                   .HasForeignKey(x => x.ServiceRequestId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Technician)
                   .WithMany()
                   .HasForeignKey(x => x.TechnicianId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
