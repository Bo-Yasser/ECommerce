using ECommerce.Domain.Entities.ProductAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;
public sealed class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("ProductImages", t =>
            t.HasCheckConstraint("CK_ProductImages_DisplayOrder", "[DisplayOrder] >= 0"));

        BaseEntityConfiguration.Configure(builder);

        builder.Property(pi => pi.ProductId)
            .IsRequired();

        builder.Property(pi => pi.Url)
            .HasMaxLength(ProductImage.MaxUrlLength)
            .IsRequired();

        builder.Property(pi => pi.StorageKey)
            .HasMaxLength(ProductImage.MaxStorageKeyLength)
            .IsRequired();

        builder.Property(pi => pi.DisplayOrder)
            .IsRequired();

        builder.HasOne<Product>()
            .WithMany(p => p.Images)
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(pi => new { pi.ProductId, pi.DisplayOrder })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(pi => new { pi.ProductId, pi.Url })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}