using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FOS.Domain.CustomerAggregate;
using FOS.Domain.CustomerAggregate.ValueObjects;

namespace FOS.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasConversion(
                customerId => customerId.Value,
                value => CustomerId.Create(value))
            .IsRequired();

        builder.Property(c => c.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Email)
            .HasMaxLength(255)
            .IsRequired();

        builder.HasIndex(c => c.Email)
            .IsUnique();

        builder.Property(c => c.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.Street)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(c => c.City)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.State)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.ZipCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(c => c.Country)
            .HasMaxLength(100)
            .IsRequired();
    }
}