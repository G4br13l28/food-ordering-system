using MediatR;
using FOS.Domain.MenuAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Menus.Commands;

public record AddMenuItemCommand(
    MenuId MenuId,
    string Name,
    string Description,
    decimal Price,
    string Category,
    bool IsAvailable = true,
    string? ImageUrl = null
) : IRequest<MenuItemId>;