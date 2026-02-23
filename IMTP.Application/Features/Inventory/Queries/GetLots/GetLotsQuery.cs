using MediatR;
using Inventory.Domain.Entities;

public record GetLotsQuery(Guid ProductId, Guid LocationId) : IRequest<List<InventoryLot>>;
