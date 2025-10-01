using AutoMapper;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Commons.Exceptions;
using FOS.Application.UseCases.Features.Menus.Commands;
using FOS.Domain.MenuAggregate.Entities;
using FOS.Domain.MenuAggregate.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FOS.Application.UseCases.Features.Menus.Handlers.Commands;

public class AddMenuItemHandler : IRequestHandler<AddMenuItemCommand, MenuItemId>
{
    private readonly IFoodOrderingDbContext _context;
    private readonly IMapper _mapper;

    public AddMenuItemHandler(IFoodOrderingDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<MenuItemId> Handle(AddMenuItemCommand request, CancellationToken cancellationToken)
    {
        var menu = await _context.Menus
            .Include(m => m.MenuItems)
            .FirstOrDefaultAsync(m => m.Id == request.MenuId, cancellationToken);

        if (menu == null)
            throw new NotFoundException($"Menu with ID {request.MenuId.Value} not found");

        var menuItem = _mapper.Map<MenuItem>(request);
        menu.AddMenuItem(menuItem);

        await _context.SaveChangesAsync(cancellationToken);

        return menuItem.Id;
    }
}