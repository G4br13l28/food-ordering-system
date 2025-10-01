using FOS.Domain.Commons;
using FOS.Domain.MenuAggregate.ValueObjects;
using FOS.Domain.MenuAggregate.Entities;
using FOS.Domain.RestaurantAggregate.ValueObjects;

namespace FOS.Domain.MenuAggregate;

public class Menu : BaseAuditableEntity
{
    public MenuId Id { get; private set; }
    public RestaurantId RestaurantId { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    private readonly List<MenuItem> _menuItems = new();
    public IReadOnlyList<MenuItem> MenuItems => _menuItems.AsReadOnly();

    private Menu() { }

    public static Menu Create(
        RestaurantId restaurantId,
        string name,
        string description)
    {
        return new Menu
        {
            Id = MenuId.NewMenuId(),
            RestaurantId = restaurantId,
            Name = name,
            Description = description
        };
    }

    public void AddMenuItem(MenuItem menuItem)
    {
        _menuItems.Add(menuItem);
    }

    public void RemoveMenuItem(MenuItemId menuItemId)
    {
        var menuItem = _menuItems.FirstOrDefault(mi => mi.Id == menuItemId);
        if (menuItem != null)
        {
            _menuItems.Remove(menuItem);
        }
    }

    public void UpdateBasicInfo(string? name, string? description)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            Name = name;
        }
        if (!string.IsNullOrWhiteSpace(description))
        {
            Description = description;
        }
    }

    
}