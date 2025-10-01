using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.MenuAggregate.Entities;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Menus.Queries;

namespace FOS.Application.UseCases.Features.Menus.Handlers.Queries;

public class GetMenuItemsByCategoryHandler : IRequestHandler<GetMenuItemsByCategoryQuery, IEnumerable<MenuItem>>
{
    private readonly IFoodOrderingDbContext _context;

    public GetMenuItemsByCategoryHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MenuItem>> Handle(GetMenuItemsByCategoryQuery request, CancellationToken cancellationToken)
    {
        return await _context.Menus
            .AsNoTracking()
            .SelectMany(m => m.MenuItems)
            .Where(mi => mi.Category == request.Category)
            .ToListAsync(cancellationToken);
    }
}