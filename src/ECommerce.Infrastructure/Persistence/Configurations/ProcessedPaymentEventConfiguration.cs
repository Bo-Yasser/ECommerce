using ECommerce.Domain.Entities.PaymentAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public sealed class ProcessedPaymentEventConfiguration : IEntityTypeConfiguration<ProcessedPaymentEvent>
{
    public void Configure(EntityTypeBuilder<ProcessedPaymentEvent> builder)
    {
        builder.ToTable("ProcessedPaymentEvents");

        BaseEntityConfiguration.Configure(builder);

        builder.Property(x => x.Provider)
            .HasMaxLength(ProcessedPaymentEvent.MaxPaymentProviderLength)
            .IsRequired();

        builder.Property(x => x.EventId)
            .HasMaxLength(ProcessedPaymentEvent.MaxEventIdLength)
            .IsRequired();

        builder.Property(x => x.EventType)
            .HasMaxLength(ProcessedPaymentEvent.MaxEventTypeLength)
            .IsRequired();

        builder.Property(x => x.PaymentReference)
            .HasMaxLength(ProcessedPaymentEvent.MaxPaymentReferenceLength);

        builder.HasIndex(x => new { x.Provider, x.EventId })
            .IsUnique();
    }
}