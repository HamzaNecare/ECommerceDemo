using ECommerceDemo.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceDemo.Data.Configurations
{
    internal class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasColumnType("varchar(50)").HasMaxLength(50);
            builder.Property(x => x.Surname).IsRequired().HasColumnType("varchar(50)").HasMaxLength(50);
            builder.Property(x => x.Email).IsRequired().HasColumnType("varchar(50)").HasMaxLength(50);
            builder.HasIndex(x => x.Email).IsUnique();
            builder.Property(x => x.Phone).HasColumnType("varchar(15)").HasMaxLength(50);
            builder.Property(x => x.Password).IsRequired().HasColumnType("varchar(256)").HasMaxLength(256);
            builder.Property(x => x.Username).HasColumnType("varchar(50)").HasMaxLength(50);
            builder.HasData(
                new AppUser
                {
                    Id = 1,
                    CreateDate = DateTime.Now,
                    Username = "Admin",
                    Email = "admin@admin.com",
                    IsActive = true,
                    IsAdmin = true,
                    Name = "Test",
                    Password = "Admin1234",
                    Surname = "User",
                }
                );
        }
    }
}
