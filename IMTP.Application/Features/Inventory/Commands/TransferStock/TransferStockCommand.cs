using MediatR;

namespace IMTP.Application.Features.Inventory.Commands.TransferStock
{
    public class TransferStockCommand : IRequest<TransferStockResponse>
    {
        public Guid ProductId { get; set; }
        public Guid SourceLocationId { get; set; }
        public Guid DestinationLocationId { get; set; }
        public int Quantity { get; set; }
        public string? Reason { get; set; }
        public string CurrentUserId { get; set; } = default!;
    }

    public class TransferStockResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = default!;
        public Guid SourceTransactionId { get; set; }
        public Guid DestinationTransactionId { get; set; }
    }
}
