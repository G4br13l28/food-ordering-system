using MediatR;
using FOS.Domain.MenuAggregate.Entities;
using FOS.Domain.MenuAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Menus.Queries;

public record GetMenuItemsByCategoryQuery(
    MenuId MenuId,
    string Category
) : IRequest<IEnumerable<MenuItem>>;