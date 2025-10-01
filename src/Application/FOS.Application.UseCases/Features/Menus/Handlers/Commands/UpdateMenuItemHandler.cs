using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Commons.Exceptions;
using FOS.Application.UseCases.Features.Menus.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FOS.Application.UseCases.Features.Menus.Handlers.Commands;

public class UpdateMenuItemHandler : IRequestHandler<UpdateMenuItemCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public UpdateMenuItemHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateMenuItemCommand request, CancellationToken cancellationToken)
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

        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}