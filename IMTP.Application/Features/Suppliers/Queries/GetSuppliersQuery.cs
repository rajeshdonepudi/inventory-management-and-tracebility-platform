using MediatR;

namespace IMTP.Application.Features.Suppliers.Queries
{
    public record SupplierDto(Guid Id, string Name, string? ContactEmail, string? Phone, string? Address, bool IsActive, DateTime CreatedAt);

    public record GetSuppliersQuery() : IRequest<List<SupplierDto>>;
}
