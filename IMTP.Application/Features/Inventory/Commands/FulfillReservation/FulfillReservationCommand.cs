using MediatR;

namespace IMTP.Application.Features.Inventory.Commands.FulfillReservation
{
    public class FulfillReservationCommand : IRequest<int>
    {
        public Guid ProductId { get; }
        public Guid LocationId { get; }
        public int Quantity { get; }
        public string SourceReferenceId { get; }
        public string SourceSystem { get; }
        public string? CorrelationId { get; }
        public byte[]? RowVersion { get; }

        public FulfillReservationCommand(
            Guid productId,
            Guid locationId,
            int quantity,
            string sourceReferenceId,
            string sourceSystem,
            string? correlationId,
            byte[]? rowVersion = null)
        {
            ProductId = productId;
            LocationId = locationId;
            Quantity = quantity;
            SourceReferenceId = sourceReferenceId;
            SourceSystem = sourceSystem;
            CorrelationId = correlationId;
            RowVersion = rowVersion;
        }
    }
}
