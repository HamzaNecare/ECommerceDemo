using ECommerceDemo.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceDemo.Data.Configurations
{
    internal class CouponConfiguration : IEntityTypeConfiguration<Coupon>
    {
        public void Configure(EntityTypeBuilder<Coupon> builder)
        {
            builder.Property(x => x.Code).IsRequired().HasColumnType("varchar(30)").HasMaxLength(30);
            builder.Property(x => x.Value).HasPrecision(18, 2);
            builder.Property(x => x.MinTotal).HasPrecision(18, 2);
            builder.HasIndex(x => x.Code).IsUnique();
        }
    }
}
