using MediatR;
using FOS.Domain.MenuAggregate.ValueObjects;
using FOS.Domain.RestaurantAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Menus.Commands;

public record CreateMenuCommand(
    RestaurantId RestaurantId,
    string Name,
    string Description
) : IRequest<MenuId>;