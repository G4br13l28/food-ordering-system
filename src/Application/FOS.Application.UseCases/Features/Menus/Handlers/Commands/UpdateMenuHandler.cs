using MediatR;
using Microsoft.EntityFrameworkCore;
using FOS.Domain.MenuAggregate;
using FOS.Domain.MenuAggregate.ValueObjects;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Menus.Commands;
using FOS.Application.UseCases.Commons.Exceptions;

namespace FOS.Application.UseCases.Features.Menus.Handlers.Commands;

public class UpdateMenuHandler : IRequestHandler<UpdateMenuCommand, bool>
{
    private readonly IFoodOrderingDbContext _context;

    public UpdateMenuHandler(IFoodOrderingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await _context.Menus
            .FirstOrDefaultAsync(m => m.Id == request.MenuId, cancellationToken);

        if (menu == null)
            throw new NotFoundException($"Menu with ID {request.MenuId.Value} not found");

        menu.UpdateBasicInfo(request.Name, request.Description);

        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }
}
