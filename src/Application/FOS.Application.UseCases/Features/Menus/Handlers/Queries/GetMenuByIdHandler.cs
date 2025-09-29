using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.MenuAggregate;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Menus.Queries;

namespace FOS.Application.UseCases.Features.Menus.Handlers.Queries;

public class GetMenuByIdHandler : IRequestHandler<GetMenuByIdQuery, Menu?>
{
    private readonly IFoodOrderingDbContext _context;

    public GetMenuByIdHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<Menu?> Handle(GetMenuByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Menus
            .Include(m => m.MenuItems)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == request.MenuId, cancellationToken);
    }
}