using ammarha.Domain.Entities;
using ammarha.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ammarha.Infrastructure.Persistence.Configurations
{
    public class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
    {
        public void Configure(EntityTypeBuilder<ServiceRequest> builder)
        {
            builder.ToTable("ServiceRequests");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ClientId)
                   .IsRequired();

            builder.Property(x => x.ProblemDescription)
                   .HasMaxLength(2000)
                   .IsRequired();

            builder.Property(x => x.PreferredDate)
                   .IsRequired();

            builder.Property(x => x.PreferredTime)
                   .IsRequired();

            builder.Property(x => x.RequestType)
                   .HasConversion<int>()
                   .IsRequired();

            builder.Property(x => x.Status)
                   .HasConversion<int>()
                   .IsRequired();

            builder.HasOne(x => x.ServiceCategory)
                   .WithMany()
                   .HasForeignKey(x => x.ServiceCategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Address)
                   .WithMany()
                   .HasForeignKey(x => x.AddressId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                   .WithMany()
                   .HasForeignKey(x => x.ClientId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Technician)
                   .WithMany(x => x.ServiceRequests)
                   .HasForeignKey(x => x.TechnicianId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
