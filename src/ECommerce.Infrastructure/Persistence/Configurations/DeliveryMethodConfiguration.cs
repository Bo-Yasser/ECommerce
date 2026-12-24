using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public sealed class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethod>
{
    public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
    {
        builder.ToTable("DeliveryMethods", t =>
        {
            t.HasCheckConstraint("CK_DeliveryMethods_BasePriceUsd", "[BasePriceUsd] >= 0");
            t.HasCheckConstraint("CK_DeliveryMethods_DisplayOrder", $"[DisplayOrder] >= 0 AND [DisplayOrder] <= {DeliveryMethod.MaxDisplayOrderNumber}");
        });

        BaseEntityConfiguration.Configure(builder);

        builder.Property(dm => dm.Name)
            .HasMaxLength(DeliveryMethod.MaxNameLength)
            .IsRequired();

        builder.Property(dm => dm.Description)
            .HasMaxLength(DeliveryMethod.MaxDescriptionLength)
            .IsRequired(false);

        builder.Property(dm => dm.EstimatedDeliveryTime)
            .HasMaxLength(DeliveryMethod.MaxDeliveryTimeLength)
            .IsRequired();

        builder.Property(dm => dm.BasePriceUsd)
            .HasPrecision(MoneyRules.Precision, MoneyRules.Scale);

        builder.OwnsMany<CurrencyPriceOverride>(
            d => d.PriceOverrides,
            prices =>
            {
                prices.ToTable("DeliveryMethodPriceOverrides");

                prices.WithOwner()
                    .HasForeignKey("DeliveryMethodId");

                prices.Property(price => price.CurrencyCode)
                    .HasMaxLength(3)
                    .IsRequired();

                prices.Property(price => price.Amount)
                    .HasPrecision(MoneyRules.Precision, MoneyRules.Scale)
                    .IsRequired();

                prices.HasKey(
                    "DeliveryMethodId",
                    nameof(CurrencyPriceOverride.CurrencyCode));

                prices.ToTable(table =>
                    table.HasCheckConstraint(
                        "CK_DeliveryMethodPriceOverrides_Amount",
                        "[Amount] >= 0"));
            });

        builder.Navigation(dm => dm.PriceOverrides)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property(dm => dm.IsAvailable)
            .HasDefaultValue(true);

        builder.Property(dm => dm.DisplayOrder)
            .HasDefaultValue(0);

        builder.Property(dm => dm.RowVersion)
            .IsRowVersion();

        builder.HasIndex(dm => dm.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(dm => new { dm.IsAvailable, dm.DisplayOrder })
            .HasFilter("[IsDeleted] = 0");
    }
}