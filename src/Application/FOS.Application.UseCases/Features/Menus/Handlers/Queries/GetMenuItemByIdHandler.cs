using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.MenuAggregate.Entities;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Menus.Queries;

namespace FOS.Application.UseCases.Features.Menus.Handlers.Queries;

public class GetMenuItemByIdHandler : IRequestHandler<GetMenuItemByIdQuery, MenuItem?>
{
    private readonly IFoodOrderingDbContext _context;

    public GetMenuItemByIdHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<MenuItem?> Handle(GetMenuItemByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Menus
            .AsNoTracking()
            .SelectMany(m => m.MenuItems)
            .FirstOrDefaultAsync(mi => mi.Id == request.MenuItemId, cancellationToken);
    }
}