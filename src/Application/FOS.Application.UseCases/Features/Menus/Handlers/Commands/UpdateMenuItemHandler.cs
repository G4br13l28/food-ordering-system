using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.MenuAggregate;
using FOS.Domain.MenuAggregate.ValueObjects;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Menus.Commands;

namespace FOS.Application.UseCases.Features.Menus.Handlers.Commands;

public class UpdateMenuItemHandler : IRequestHandler<UpdateMenuItemCommand, MenuItemId>
{
    private readonly IFoodOrderingDbContext _context;

    public UpdateMenuItemHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<MenuItemId> Handle(UpdateMenuItemCommand request, CancellationToken cancellationToken)
    {
        var menu = await _context.Menus
            .Include(m => m.MenuItems)
            .FirstOrDefaultAsync(m => m.MenuItems.Any(mi => mi.Id == request.MenuItemId), cancellationToken);

        if (menu == null)
            throw new NotFoundException($"Menu containing MenuItem with ID {request.MenuItemId.Value} not found");

        var menuItem = menu.MenuItems.First(mi => mi.Id == request.MenuItemId);

        menuItem.UpdateDetails(
            request.Name,
            request.Description,
            request.Price,
            request.Category,
            request.IsAvailable,
            request.ImageUrl);

        await _context.SaveChangesAsync(cancellationToken);

        return menuItem.Id;
    }
}