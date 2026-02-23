using MediatR;

namespace IMTP.Application.Features.Suppliers.Commands
{
    public record CreateSupplierCommand(
        string Name,
        string? ContactEmail,
        string? Phone,
        string? Address,
        string CreatedBy
    ) : IRequest<Guid>;
}
