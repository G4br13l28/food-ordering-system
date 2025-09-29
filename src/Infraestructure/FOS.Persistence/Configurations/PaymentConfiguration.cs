using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FOS.Domain.PaymentAggregate;
using FOS.Domain.PaymentAggregate.ValueObjects;
using FOS.Domain.PaymentAggregate.Enums;
using FOS.Domain.OrderAggregate.ValueObjects;

namespace FOS.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                paymentId => paymentId.Value,
                value => PaymentId.Create(value))
            .IsRequired();

        builder.Property(x => x.OrderId)
            .HasConversion(
                orderId => orderId.Value,
                value => OrderId.Create(value))
            .IsRequired();

        builder.Property(x => x.PaymentMethod)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.TransactionId)
            .HasMaxLength(100);

        builder.Property(x => x.PaymentGateway)
            .HasMaxLength(100);

        builder.Property(x => x.ProcessedAt)
            .IsRequired(false);

        builder.Property(x => x.FailureReason)
            .HasMaxLength(500);

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(x => x.CreatedBy)
            .HasMaxLength(100);

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.Property(x => x.UpdatedBy)
            .HasMaxLength(100);

        builder.HasIndex(x => x.OrderId)
            .HasDatabaseName("IX_Payment_OrderId");

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_Payment_Status");

        builder.HasIndex(x => x.TransactionId)
            .HasDatabaseName("IX_Payment_TransactionId");

        builder.ToTable("Payments");
    }
}