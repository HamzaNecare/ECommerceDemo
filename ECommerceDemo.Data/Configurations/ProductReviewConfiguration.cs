using ECommerceDemo.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceDemo.Data.Configurations
{
    internal class ProductReviewConfiguration : IEntityTypeConfiguration<ProductReview>
    {
        public void Configure(EntityTypeBuilder<ProductReview> builder)
        {
            builder.Property(x => x.Comment).IsRequired().HasMaxLength(1000);
            // Bir üye bir ürüne tek yorum yazar, sonra onu değiştirebilir.
            builder.HasIndex(x => new { x.ProductId, x.AppUserId }).IsUnique();
        }
    }
}
