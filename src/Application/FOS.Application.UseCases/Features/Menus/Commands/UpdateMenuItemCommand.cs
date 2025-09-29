using MediatR;
using FOS.Domain.MenuAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Menus.Commands;

public record UpdateMenuItemCommand(
    MenuItemId MenuItemId,
    string? Name = null,
    string? Description = null,
    decimal? Price = null,
    string? Category = null,
    bool? IsAvailable = null,
    string? ImageUrl = null
) : IRequest<bool>;