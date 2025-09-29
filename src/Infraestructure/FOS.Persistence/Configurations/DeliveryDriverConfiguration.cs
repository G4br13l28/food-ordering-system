using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FOS.Domain.DeliveryDriverAggregate;
using FOS.Domain.DeliveryDriverAggregate.ValueObjects;
using FOS.Domain.DeliveryDriverAggregate.Enums;

namespace FOS.Persistence.Configurations;

public class DeliveryDriverConfiguration : IEntityTypeConfiguration<DeliveryDriver>
{
    public void Configure(EntityTypeBuilder<DeliveryDriver> builder)
    {
        builder.ToTable("DeliveryDrivers");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .HasConversion(
                driverId => driverId.Value,
                value => DeliveryDriverId.Create(value))
            .IsRequired();

        builder.Property(d => d.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(d => d.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(d => d.Email)
            .HasMaxLength(255)
            .IsRequired();

        builder.HasIndex(d => d.Email)
            .IsUnique();

        builder.Property(d => d.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(d => d.LicenseNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(d => d.LicenseNumber)
            .IsUnique();

        builder.Property(d => d.VehicleType)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(d => d.VehiclePlate)
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(d => d.VehiclePlate)
            .IsUnique();

        builder.Property(d => d.Status)
            .HasConversion<int>()
            .IsRequired();
    }
}