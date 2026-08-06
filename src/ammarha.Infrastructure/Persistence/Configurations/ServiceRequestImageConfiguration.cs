using ammarha.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ammarha.Infrastructure.Persistence.Configurations
{
    public class ServiceRequestImageConfiguration : IEntityTypeConfiguration<ServiceRequestImage>
    {
        public void Configure(EntityTypeBuilder<ServiceRequestImage> builder)
        {
            builder.ToTable("ServiceRequestImages");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ImageUrl)
                   .HasMaxLength(1000)
                   .IsRequired();

            builder.HasOne(x => x.ServiceRequest)
                   .WithMany(x => x.Images)
                   .HasForeignKey(x => x.ServiceRequestId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
