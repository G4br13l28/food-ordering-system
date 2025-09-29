using MediatR;
using AutoMapper;
using FOS.Domain.MenuAggregate;
using FOS.Domain.MenuAggregate.ValueObjects;
using FOS.Application.Interface.Persistence;
using FOS.Application.UseCases.Features.Menus.Commands;

namespace FOS.Application.UseCases.Features.Menus.Handlers.Commands;

public class CreateMenuHandler : IRequestHandler<CreateMenuCommand, MenuId>
{
    private readonly IFoodOrderingDbContext _context;
    private readonly IMapper _mapper;

    public CreateMenuHandler(IFoodOrderingDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<MenuId> Handle(CreateMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = _mapper.Map<Menu>(request);

        _context.Menus.Add(menu);
        await _context.SaveChangesAsync(cancellationToken);

        return menu.Id;
    }
}