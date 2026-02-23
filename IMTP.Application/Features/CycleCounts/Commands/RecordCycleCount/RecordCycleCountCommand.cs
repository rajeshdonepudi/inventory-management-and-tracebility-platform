using MediatR;

namespace IMTP.Application.Features.CycleCounts.Commands.RecordCycleCount
{
    public class CycleCountItemDto
    {
        public Guid ProductId { get; set; }
        public int PhysicalQuantity { get; set; }
    }

    public class RecordCycleCountCommand : IRequest<Guid>
    {
        public string CountReference { get; }
        public Guid LocationId { get; }
        public List<CycleCountItemDto> Items { get; }

        public RecordCycleCountCommand(string countReference, Guid locationId, List<CycleCountItemDto> items)
        {
            CountReference = countReference;
            LocationId = locationId;
            Items = items ?? new List<CycleCountItemDto>();
        }
    }
}
