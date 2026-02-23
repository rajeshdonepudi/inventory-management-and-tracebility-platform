using MediatR;

namespace IMTP.Application.Features.Returns.Commands.ProcessReturn
{
    public class ProcessReturnItemDto
    {
        public Guid ProductId { get; set; }
        public Guid DestinationLocationId { get; set; }
        public int QuantityReceived { get; set; }
        public string? Condition { get; set; }
    }

    public class ProcessReturnCommand : IRequest<Guid>
    {
        public string RmaNumber { get; }
        public Guid? OriginalSalesOrderId { get; }
        public string? Reason { get; }
        public List<ProcessReturnItemDto> Items { get; }

        public ProcessReturnCommand(string rmaNumber, Guid? originalSalesOrderId, string? reason, List<ProcessReturnItemDto> items)
        {
            RmaNumber = rmaNumber;
            OriginalSalesOrderId = originalSalesOrderId;
            Reason = reason;
            Items = items ?? new List<ProcessReturnItemDto>();
        }
    }
}
