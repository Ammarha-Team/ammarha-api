using ammarha.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ammarha.Infrastructure.Persistence.Configurations
{
    public class TechnicianConfiguration : IEntityTypeConfiguration<Technician>
    {
        public void Configure(EntityTypeBuilder<Technician> builder)
        {
            builder.ToTable("Technicians");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Location)
                   .HasMaxLength(200);

            builder.Property(x => x.Rating)
                   .HasDefaultValue(0);

            builder.Property(x => x.YearsOfExperience)
                   .IsRequired();

            builder.HasOne(x => x.Profession)
                   .WithMany()
                   .HasForeignKey(x => x.ProfessionId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
