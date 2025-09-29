using MediatR;
using FOS.Domain.MenuAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Menus.Commands;

public record RemoveMenuItemCommand(
    MenuId MenuId,
    MenuItemId MenuItemId
) : IRequest<bool>;