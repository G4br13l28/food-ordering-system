using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FOS.Domain.MenuAggregate;
using FOS.Domain.MenuAggregate.ValueObjects;
using FOS.Domain.MenuAggregate.Entities;
using FOS.Domain.RestaurantAggregate.ValueObjects;

namespace FOS.Persistence.Configurations;

public class MenuConfiguration : IEntityTypeConfiguration<Menu>
{
    public void Configure(EntityTypeBuilder<Menu> builder)
    {
        builder.ToTable("Menus");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .HasConversion(
                menuId => menuId.Value,
                value => MenuId.Create(value))
            .IsRequired();

        builder.Property(m => m.RestaurantId)
            .HasConversion(
                restaurantId => restaurantId.Value,
                value => RestaurantId.Create(value))
            .IsRequired();

        builder.Property(m => m.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(m => m.Description)
            .HasMaxLength(1000)
            .IsRequired();

        // Configure MenuItems as owned entities
        builder.OwnsMany(m => m.MenuItems, menuItem =>
        {
            menuItem.ToTable("MenuItems");

            menuItem.WithOwner().HasForeignKey("MenuId");

            menuItem.HasKey(mi => mi.Id);

            menuItem.Property(mi => mi.Id)
                .HasConversion(
                    menuItemId => menuItemId.Value,
                    value => MenuItemId.Create(value))
                .IsRequired();

            menuItem.Property(mi => mi.Name)
                .HasMaxLength(200)
                .IsRequired();

            menuItem.Property(mi => mi.Description)
                .HasMaxLength(500)
                .IsRequired();

            menuItem.Property(mi => mi.Price)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            menuItem.Property(mi => mi.Category)
                .HasMaxLength(100)
                .IsRequired();

            menuItem.Property(mi => mi.IsAvailable)
                .IsRequired();

            menuItem.Property(mi => mi.ImageUrl)
                .HasMaxLength(500);
        });

        builder.HasIndex(m => m.RestaurantId);
    }
}