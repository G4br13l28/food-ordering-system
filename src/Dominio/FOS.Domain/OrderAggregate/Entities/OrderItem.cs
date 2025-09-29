using FOS.Domain.Commons;
using FOS.Domain.MenuAggregate.ValueObjects;

namespace FOS.Domain.OrderAggregate.Entities;

public class OrderItem : BaseEntity
{
    public MenuItemId MenuItemId { get; private set; }
    public string ItemName { get; private set; }
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public string? SpecialInstructions { get; private set; }
    public decimal TotalPrice => UnitPrice * Quantity;

    private OrderItem() { }

    public static OrderItem Create(
        MenuItemId menuItemId,
        string itemName,
        decimal unitPrice,
        int quantity,
        string? specialInstructions = null)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        if (unitPrice <= 0)
            throw new ArgumentException("Unit price must be greater than zero", nameof(unitPrice));

        return new OrderItem
        {
            MenuItemId = menuItemId,
            ItemName = itemName,
            UnitPrice = unitPrice,
            Quantity = quantity,
            SpecialInstructions = specialInstructions
        };
    }

    public void UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(newQuantity));

        Quantity = newQuantity;
    }

    public void UpdateSpecialInstructions(string? specialInstructions)
    {
        SpecialInstructions = specialInstructions;
    }
}