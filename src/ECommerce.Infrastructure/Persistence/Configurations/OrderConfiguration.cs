using ECommerce.Domain.Common;
using ECommerce.Domain.Entities.OrderAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders", t =>
        {
            t.HasCheckConstraint("CK_Orders_SubTotal", "[SubTotal] >= 0");
            t.HasCheckConstraint("CK_Orders_ShippingCost", "[ShippingCost] >= 0");
            t.HasCheckConstraint("CK_Orders_Total", "[Total] >= 0");
            t.HasCheckConstraint("CK_Orders_DeliveryMethodPrice", "[DeliveryMethodPrice] >= 0");
        });

        BaseEntityConfiguration.Configure(builder);

        builder.Property(o => o.UserId)
            .IsRequired();

        builder.Property(o => o.OrderStatus)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(o => o.PaymentStatus)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(o => o.SubTotal)
            .HasPrecision(MoneyRules.Precision, MoneyRules.Scale)
            .IsRequired();

        builder.Property(o => o.ShippingCost)
            .HasPrecision(MoneyRules.Precision, MoneyRules.Scale)
            .IsRequired();

        builder.Property(o => o.Total)
            .HasPrecision(MoneyRules.Precision, MoneyRules.Scale)
            .IsRequired();

        builder.Property(o => o.RowVersion)
            .IsRowVersion();

        builder.Property(o => o.Currency)
            .HasMaxLength(Order.MaxCurrencyLength)
            .IsRequired();

        builder.Property(o => o.IdempotencyKey)
            .HasMaxLength(Order.MaxIdempotencyKeyLength)
            .IsRequired(false);

        builder.Property(o => o.Carrier)
            .HasMaxLength(Order.MaxCarrierLength);

        builder.Property(o => o.TrackingNumber)
            .HasMaxLength(Order.MaxTrackingNumberLength);

        builder.ComplexProperty(o => o.DeliveryMethod, dm =>
        {
            dm.Property(d => d.DeliveryMethodName)
                .HasColumnName("DeliveryMethodName")
                .HasMaxLength(OrderDeliveryMethod.MaxNameLength)
                .IsRequired();

            dm.Property(d => d.DeliveryMethodPrice)
                .HasColumnName("DeliveryMethodPrice")
                .HasPrecision(MoneyRules.Precision, MoneyRules.Scale)
                .IsRequired();

            dm.Property(d => d.DeliveryMethodEstimatedTime)
                .HasColumnName("DeliveryMethodEstimatedTime")
                .HasMaxLength(OrderDeliveryMethod.MaxEstimatedTimeLength)
                .IsRequired();
        });

        builder.OwnsOne(o => o.ShippingAddress, sa =>
        {
            sa.Property(a => a.RecipientFirstName)
                .HasColumnName("ShippingRecipientFirstName")
                .HasMaxLength(ShippingAddress.MaxNameLength)
                .IsRequired();

            sa.Property(a => a.RecipientLastName)
                .HasColumnName("ShippingRecipientLastName")
                .HasMaxLength(ShippingAddress.MaxNameLength)
                .IsRequired();

            sa.Property(a => a.PhoneNumber)
                .HasColumnName("ShippingPhoneNumber")
                .HasMaxLength(ShippingAddress.MaxPhoneLength)
                .IsRequired();

            sa.Property(a => a.Country)
                .HasColumnName("ShippingCountry")
                .HasMaxLength(ShippingAddress.MaxCountryLength)
                .IsRequired();

            sa.Property(a => a.City)
                .HasColumnName("ShippingCity")
                .HasMaxLength(ShippingAddress.MaxCityLength)
                .IsRequired();

            sa.Property(a => a.Street)
                .HasColumnName("ShippingStreet")
                .HasMaxLength(ShippingAddress.MaxStreetLength)
                .IsRequired();

            sa.Property(a => a.PostalCode)
                .HasColumnName("ShippingPostalCode")
                .HasMaxLength(ShippingAddress.MaxPostalCodeLength)
                .IsRequired();

            sa.HasIndex(a => a.PhoneNumber)
                .HasFilter("[IsDeleted] = 0");
        });

        builder.ComplexProperty(o => o.ExchangeRateSnapshot, quote =>
        {
            quote.Property(q => q.BaseCurrency)
                .HasColumnName("ExchangeRateBaseCurrency")
                .HasMaxLength(OrderExchangeRateSnapshot.MaxCurrencyCodeLength)
                .IsRequired();

            quote.Property(q => q.QuoteCurrency)
                .HasColumnName("ExchangeRateQuoteCurrency")
                .HasMaxLength(OrderExchangeRateSnapshot.MaxCurrencyCodeLength)
                .IsRequired();

            quote.Property(q => q.Rate)
                .HasColumnName("ExchangeRate")
                .HasPrecision(28, 12)
                .IsRequired();

            quote.Property(q => q.RateDate)
                .HasColumnName("ExchangeRateDate")
                .HasColumnType("date")
                .IsRequired();

            quote.Property(q => q.Provider)
                .HasColumnName("ExchangeRateProvider")
                .HasMaxLength(OrderExchangeRateSnapshot.MaxProviderLength)
                .IsRequired();
        });

        builder.HasMany(o => o.PaymentAttempts)
            .WithOne()
            .HasForeignKey(o => o.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(o => o.PaymentAttempts)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Ignore(o => o.CurrentPaymentAttempt);

        builder.Navigation(o => o.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(o => o.OrderStatus)
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(o => o.DeliveryMethodId)
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(o => new { o.UserId, o.OrderStatus })
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(o => new { o.UserId, o.CreatedAt })
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(o => new { o.UserId, o.IdempotencyKey })
            .HasFilter("[IdempotencyKey] IS NOT NULL")
            .IsUnique();

        builder.HasIndex(o => o.TrackingNumber)
            .HasFilter("[TrackingNumber] IS NOT NULL");
    }
}