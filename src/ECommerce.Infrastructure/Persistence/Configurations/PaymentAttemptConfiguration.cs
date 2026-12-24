using ECommerce.Domain.Common;
using ECommerce.Domain.Entities.OrderAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public sealed class PaymentAttemptConfiguration
    : IEntityTypeConfiguration<PaymentAttempt>
{
    public void Configure(EntityTypeBuilder<PaymentAttempt> builder)
    {
        builder.ToTable("PaymentAttempts");

        BaseEntityConfiguration.Configure(builder);

        builder.Property(x => x.OrderId)
            .IsRequired();

        builder.Property(x => x.AttemptNumber)
            .IsRequired();

        builder.Property(x => x.PaymentProvider)
            .HasMaxLength(PaymentAttempt.MaxPaymentProviderLength)
            .IsRequired();

        builder.Property(x => x.PaymentReference)
            .HasMaxLength(PaymentAttempt.MaxPaymentReferenceLength);

        builder.Property(x => x.Amount)
            .HasPrecision(MoneyRules.Precision, MoneyRules.Scale)
            .IsRequired();

        builder.Property(x => x.Currency)
            .HasMaxLength(PaymentAttempt.MaxCurrencyLength)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(x => new { x.OrderId, x.AttemptNumber })
            .IsUnique();

        builder.HasIndex(x => new { x.PaymentProvider, x.PaymentReference })
            .IsUnique()
            .HasFilter("[PaymentReference] IS NOT NULL");
    }
}