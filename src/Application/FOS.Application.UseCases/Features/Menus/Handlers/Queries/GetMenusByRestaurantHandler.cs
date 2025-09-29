using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.MenuAggregate;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Menus.Queries;

namespace FOS.Application.UseCases.Features.Menus.Handlers.Queries;

public class GetMenusByRestaurantHandler : IRequestHandler<GetMenusByRestaurantQuery, List<Menu>>
{
    private readonly IFoodOrderingDbContext _context;

    public GetMenusByRestaurantHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<List<Menu>> Handle(GetMenusByRestaurantQuery request, CancellationToken cancellationToken)
    {
        return await _context.Menus
            .Include(m => m.MenuItems)
            .AsNoTracking()
            .Where(m => m.RestaurantId == request.RestaurantId)
            .ToListAsync(cancellationToken);
    }
}