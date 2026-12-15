using ECommerceDemo.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceDemo.Data.Configurations
{
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(x => x.PaymentType).IsRequired().HasMaxLength(50);
            builder.Property(x => x.TotalPrice).HasPrecision(18, 2);
            builder.Property(x => x.Discount).HasPrecision(18, 2);
            builder.Property(x => x.CouponCode).HasColumnType("varchar(30)").HasMaxLength(30);
            builder.Property(x => x.FullName).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Phone).IsRequired().HasMaxLength(15);
            builder.Property(x => x.City).IsRequired().HasMaxLength(50);
            builder.Property(x => x.District).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Address).IsRequired().HasMaxLength(250);
            builder.Property(x => x.Note).HasMaxLength(250);
            builder.Property(x => x.CargoCompany).HasMaxLength(50);
            builder.Property(x => x.TrackingNumber).HasMaxLength(50);
            builder.Property(x => x.ReturnReason).HasMaxLength(500);
            builder.Property(x => x.ReturnAnswer).HasMaxLength(500);
            builder.HasIndex(x => new { x.AppUserId, x.CheckoutKey }).IsUnique();
            builder.HasOne(x => x.AppUser).WithMany().HasForeignKey(x => x.AppUserId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Coupon).WithMany().HasForeignKey(x => x.CouponId).OnDelete(DeleteBehavior.SetNull);
            // "Bu üye bu kuponu kullandı mı?" sorgusu başka üyelerin siparişlerine dokunmadan cevaplansın
            builder.HasIndex(x => new { x.CouponId, x.AppUserId, x.Status });
        }
    }
}
