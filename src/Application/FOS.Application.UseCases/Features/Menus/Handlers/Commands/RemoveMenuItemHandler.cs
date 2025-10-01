using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Menus.Commands;
using FOS.Application.UseCases.Features.Payments.Handlers.Commands;
using FOS.Application.UseCases.Commons.Exceptions;

namespace FOS.Application.UseCases.Features.Menus.Handlers.Commands;

public class RemoveMenuItemHandler : IRequestHandler<RemoveMenuItemCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public RemoveMenuItemHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(RemoveMenuItemCommand request, CancellationToken cancellationToken)
    {
        var menu = await _context.Menus
            .Include(m => m.MenuItems)
            .FirstOrDefaultAsync(m => m.MenuItems.Any(mi => mi.Id == request.MenuItemId), cancellationToken);

        if (menu == null)
            throw new NotFoundException($"Menu containing MenuItem with ID {request.MenuItemId.Value} not found");

        var menuItem = menu.MenuItems.First(mi => mi.Id == request.MenuItemId);
        menu.RemoveMenuItem(menuItem.Id);

        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}