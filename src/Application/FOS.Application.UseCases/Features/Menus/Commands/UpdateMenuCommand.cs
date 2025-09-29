using MediatR;
using FOS.Domain.MenuAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Menus.Commands;

public record UpdateMenuCommand(
    MenuId MenuId,
    string? Name = null,
    string? Description = null
) : IRequest<bool>;