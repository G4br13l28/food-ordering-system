using FOS.Domain.OrderAggregate;
using FOS.Domain.PaymentAggregate;
using FOS.Domain.CustomerAggregate;
using FOS.Domain.RestaurantAggregate;
using FOS.Domain.DeliveryDriverAggregate;
using FOS.Domain.MenuAggregate;
using Microsoft.EntityFrameworkCore;

namespace FOS.Application.Interface.Persistence;

public interface IFoodOrderingDbContext
{
    // Refactored aggregates
    DbSet<Order> Orders { get; set; }
    DbSet<Payment> Payments { get; set; }

    // New aggregates
    DbSet<Customer> Customers { get; set; }
    DbSet<Restaurant> Restaurants { get; set; }
    DbSet<DeliveryDriver> DeliveryDrivers { get; set; }
    DbSet<Menu> Menus { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
