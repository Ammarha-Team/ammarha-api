using ammarha.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ammarha.Infrastructure.Persistence.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(x => x.FullName)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(x => x.Role)
                   .HasConversion<int>();

            builder.OwnsMany(x => x.RefreshTokens, rt =>
            {
                rt.WithOwner().HasForeignKey("UserId");

                rt.Property<int>("Id");

                rt.HasKey("Id");

                rt.Property(x => x.Token)
                  .IsRequired();

                rt.Property(x => x.ExpiresOn)
                  .IsRequired();

                rt.Ignore(x => x.PlainToken);
            });
        }
    }
}
