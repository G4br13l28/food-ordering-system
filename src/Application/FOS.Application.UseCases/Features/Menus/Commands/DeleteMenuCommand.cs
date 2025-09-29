using MediatR;
using FOS.Domain.MenuAggregate.ValueObjects;

namespace FOS.Application.UseCases.Features.Menus.Commands;

public record DeleteMenuCommand(
    MenuId MenuId
) : IRequest<bool>;