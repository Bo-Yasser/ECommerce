using ECommerce.Domain.Common;
using ECommerce.Domain.Entities.Pricing;
using ECommerce.Domain.Entities.ProductAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;


public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", t =>
        {
            t.HasCheckConstraint("CK_Products_BasePriceUsd", "[BasePriceUsd] >= 0");
        });

        BaseEntityConfiguration.Configure(builder);

        builder.Property(p => p.Name)
            .HasMaxLength(Product.MaxNameLength)
            .IsRequired();

        builder.Property(p => p.Description)
            .HasMaxLength(Product.MaxDescriptionLength)
            .IsRequired();

        builder.Property(p => p.MainPictureUrl)
            .HasMaxLength(Product.MaxMainPictureUrlLength)
            .IsRequired();

        builder.Property(p => p.MainPictureStorageKey)
            .HasMaxLength(Product.MaxMainPictureStorageKeyLength)
            .IsRequired();

        builder.Property(p => p.Sku)
           .HasMaxLength(Product.MaxSkuLength)
           .IsRequired();

        builder.Property(p => p.RowVersion)
            .IsRowVersion();

        builder.HasOne(p => p.ProductBrand)
            .WithMany(pb => pb.Products)
            .HasForeignKey(p => p.ProductBrandId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(p => p.ProductType)
            .WithMany(pt => pt.Products)
            .HasForeignKey(p => p.ProductTypeId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Property(product => product.BasePriceUsd)
            .HasPrecision(MoneyRules.Precision, MoneyRules.Scale);

        builder.OwnsMany<CurrencyPriceOverride>(
            p => p.PriceOverrides,
            prices =>
            {
                prices.ToTable("ProductPriceOverrides");

                prices.WithOwner()
                    .HasForeignKey("ProductId");

                prices.Property(price => price.CurrencyCode)
                    .HasMaxLength(3)
                    .IsRequired();

                prices.Property(price => price.Amount)
                    .HasPrecision(MoneyRules.Precision, MoneyRules.Scale)
                    .IsRequired();

                prices.HasKey(
                    "ProductId",
                    nameof(CurrencyPriceOverride.CurrencyCode));

                prices.ToTable(table =>
                    table.HasCheckConstraint(
                        "CK_ProductPriceOverrides_Amount",
                        "[Amount] >= 0"));
            });

        builder.Navigation(p => p.PriceOverrides)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(p => p.Images)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(p => p.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(p => p.BasePriceUsd)
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(p => p.Sku)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        // Override Foreign Key default Indexes to Filtered Indexes
        builder.HasIndex(p => p.ProductBrandId)
             .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(p => p.ProductTypeId)
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(p => p.MainPictureUrl)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(p => p.MainPictureStorageKey)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

    }
}
