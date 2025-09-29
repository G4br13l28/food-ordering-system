using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FOS.Domain.RestaurantAggregate;
using FOS.Domain.RestaurantAggregate.ValueObjects;
using FOS.Domain.RestaurantAggregate.Enums;

namespace FOS.Persistence.Configurations;

public class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.ToTable("Restaurants");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasConversion(
                restaurantId => restaurantId.Value,
                value => RestaurantId.Create(value))
            .IsRequired();

        builder.Property(r => r.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.Description)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(r => r.Email)
            .HasMaxLength(255)
            .IsRequired();

        builder.HasIndex(r => r.Email)
            .IsUnique();

        builder.Property(r => r.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(r => r.Street)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(r => r.City)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(r => r.State)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(r => r.ZipCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(r => r.Country)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(r => r.CuisineType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(r => r.OpeningTime)
            .IsRequired();

        builder.Property(r => r.ClosingTime)
            .IsRequired();

        builder.Property(r => r.Status)
            .HasConversion<int>()
            .IsRequired();
    }
}