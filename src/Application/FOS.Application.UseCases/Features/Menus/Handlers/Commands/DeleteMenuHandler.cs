using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Menus.Commands;
using FOS.Application.UseCases.Commons.Exceptions;

namespace FOS.Application.UseCases.Features.Menus.Handlers.Commands;

public class DeleteMenuHandler : IRequestHandler<DeleteMenuCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public DeleteMenuHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await _context.Menus
            .Include(m => m.MenuItems)
            .FirstOrDefaultAsync(m => m.Id == request.MenuId, cancellationToken);

        if (menu == null)
            throw new NotFoundException($"Menu with ID {request.MenuId.Value} not found");

        _context.Menus.Remove(menu);
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}