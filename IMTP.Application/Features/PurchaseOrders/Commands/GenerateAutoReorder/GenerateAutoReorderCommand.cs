using MediatR;
using System.Collections.Generic;

namespace IMTP.Application.Features.PurchaseOrders.Commands.GenerateAutoReorder
{
    public class GenerateAutoReorderCommand : IRequest<GenerateAutoReorderResult>
    {
        public string TriggeredBy { get; set; } = "System";

        public GenerateAutoReorderCommand(string triggeredBy)
        {
            TriggeredBy = triggeredBy;
        }
    }

    public class GenerateAutoReorderResult
    {
        public int PurchaseOrdersCreated { get; set; }
        public int ItemsReordered { get; set; }
        public List<string> Messages { get; set; } = new List<string>();
    }
}
