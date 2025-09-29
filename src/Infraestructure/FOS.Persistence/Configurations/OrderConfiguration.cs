using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FOS.Domain.OrderAggregate;
using FOS.Domain.OrderAggregate.ValueObjects;
using FOS.Domain.OrderAggregate.Enums;
using FOS.Domain.CustomerAggregate.ValueObjects;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;
using FOS.Domain.MenuAggregate.ValueObjects;
using FOS.Domain.Enums;

namespace FOS.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                orderId => orderId.Value,
                value => OrderId.Create(value))
            .IsRequired();

        builder.Property(x => x.OrderNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.CustomerName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.CustomerPhone)
            .HasMaxLength(20);

        builder.Property(x => x.CustomerEmail)
            .HasMaxLength(255);

        builder.Property(x => x.OrderType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.TotalAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.DeliveryAddress)
            .HasMaxLength(500);

        builder.Property(x => x.EstimatedDeliveryTime)
            .IsRequired(false);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(x => x.CreatedBy)
            .HasMaxLength(100);

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.Property(x => x.UpdatedBy)
            .HasMaxLength(100);

        // Add nullable foreign key properties
        builder.Property(x => x.CustomerId)
            .HasConversion(
                customerId => customerId.HasValue ? customerId.Value.Value : (Guid?)null,
                value => value.HasValue ? CustomerId.Create(value.Value) : null)
            .IsRequired(false);

        builder.Property(x => x.RestaurantId)
            .HasConversion(
                restaurantId => restaurantId.HasValue ? restaurantId.Value.Value : (Guid?)null,
                value => value.HasValue ? RestaurantId.Create(value.Value) : null)
            .IsRequired(false);

        builder.Property(x => x.DeliveryDriverId)
            .HasConversion(
                driverId => driverId.HasValue ? driverId.Value.Value : (Guid?)null,
                value => value.HasValue ? DeliveryDriverId.Create(value.Value) : null)
            .IsRequired(false);

        // Additional properties
        builder.Property(x => x.DeliveryTime)
            .IsRequired(false);

        builder.Property(x => x.CancellationReason)
            .HasMaxLength(500);

        builder.OwnsMany(x => x.OrderItems, orderItem =>
        {
            orderItem.Property(oi => oi.MenuItemId)
                .HasConversion(
                    menuItemId => menuItemId.Value,
                    value => MenuItemId.Create(value))
                .IsRequired();

            orderItem.Property(oi => oi.ItemName)
                .IsRequired()
                .HasMaxLength(200);

            orderItem.Property(oi => oi.UnitPrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            orderItem.Property(oi => oi.Quantity)
                .IsRequired();

            orderItem.Property(oi => oi.SpecialInstructions)
                .HasMaxLength(500);

            orderItem.ToTable("OrderItems");
        });

        builder.HasIndex(x => x.OrderNumber)
            .IsUnique()
            .HasDatabaseName("IX_Order_OrderNumber");

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_Order_Status");

        builder.HasIndex(x => x.CreatedAt)
            .HasDatabaseName("IX_Order_CreatedAt");

        builder.ToTable("Orders");
    }
}