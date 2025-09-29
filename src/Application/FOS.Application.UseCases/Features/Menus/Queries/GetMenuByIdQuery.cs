using MediatR;
using FOS.Domain.MenuAggregate;
using FOS.Domain.MenuAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Menus.Queries;

public record GetMenuByIdQuery(
    MenuId MenuId
) : IRequest<Menu?>;