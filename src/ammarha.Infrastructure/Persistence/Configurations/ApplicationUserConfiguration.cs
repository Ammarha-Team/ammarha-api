using ammarha.Domain.Enums;
using ammarha.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ammarha.Infrastructure.Persistence.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(x => x.FullName)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(x => x.Location)
                   .HasMaxLength(200);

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

            builder.Property(x => x.AccountStatus)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

            //var hasher = new PasswordHasher<ApplicationUser>();
            builder.HasData(
                 new ApplicationUser
                 {
                     Id = "8e445865-a24d-4543-a6c6-9443d048cdb9",
                     Email = "admin@ammarha.com",
                     NormalizedEmail = "ADMIN@AMMARHA.COM",
                     FullName = "System Admin",
                     UserName = "admin@ammarha.com",
                     NormalizedUserName = "ADMIN@AMMARHA.COM",
                     PasswordHash = "AQAAAAIAAYagAAAAEDtcvSgODBVWd4qsgD3WH1+qXOUcz8Ro4IIYkmm0yzVRIJPWaM9OtsUINQ1TOBHXfg==",
                     EmailConfirmed = true,
                     AccountStatus = AccountStatus.Active,
                     Role = UserRole.Admin,
                     SecurityStamp = "2360a538-d5e6-478a-839c-26e56c7e58ec",
                     ConcurrencyStamp = "04e708e7-57c2-4178-8d50-7cb9e84e0ef9",
                 });
        }
    }
}
