using Microsoft.EntityFrameworkCore;
using FOS.Domain.Commons;
using FOS.Domain.OrderAggregate;
using FOS.Domain.PaymentAggregate;
using FOS.Domain.CustomerAggregate;
using FOS.Domain.RestaurantAggregate;
using FOS.Domain.DeliveryDriverAggregate;
using FOS.Domain.MenuAggregate;
using FOS.Persistence.Configurations;
using System.Reflection;
using FOS.Persistence.Interceptors;
using FOS.Application.Interface.Persistence;

namespace FOS.Persistence.Context;

public class FoodOrderingDbContext : DbContext, IFoodOrderingDbContext
{
    public readonly AuditableEntitySaveChangesInterceptor _auditableEntitySaveChangesInterceptor;
    public FoodOrderingDbContext(DbContextOptions<FoodOrderingDbContext> options,
        AuditableEntitySaveChangesInterceptor auditableEntitySaveChangesInterceptor) : base(options)
    {
        _auditableEntitySaveChangesInterceptor = auditableEntitySaveChangesInterceptor;
    }

    // Refactored aggregates
    public DbSet<Order> Orders { get; set; }
    public DbSet<Payment> Payments { get; set; }

    // New aggregates
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Restaurant> Restaurants { get; set; }
    public DbSet<DeliveryDriver> DeliveryDrivers { get; set; }
    public DbSet<Menu> Menus { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        //modelBuilder.ApplyConfiguration(new CatalogConfiguration());
        //modelBuilder.ApplyConfiguration(new OrderConfiguration());
        //modelBuilder.ApplyConfiguration(new PaymentConfiguration());

        modelBuilder.Ignore<BaseEvent>();
        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_auditableEntitySaveChangesInterceptor);

        base.OnConfiguring(optionsBuilder);
    }
}