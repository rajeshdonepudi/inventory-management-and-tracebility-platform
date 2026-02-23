using MediatR;

namespace IMTP.Application.Features.Suppliers.Queries.GetSupplierScorecard
{
    public class SupplierScorecardDto
    {
        public Guid SupplierId { get; set; }
        public string SupplierName { get; set; } = default!;
        public int TotalPurchaseOrders { get; set; }
        public int FulfilledOrders { get; set; }
        public int ActiveDraftOrders { get; set; }
        public decimal TotalSpend { get; set; }
        // Simplistic Reliability: Fulfilled / (Fulfilled + Draft/Other if we had a "Cancelled" status, but for now just ratio of fulfilled to total)
        public double ReliabilityScore { get; set; } 
    }

    public class GetSupplierScorecardQuery : IRequest<SupplierScorecardDto>
    {
        public Guid SupplierId { get; set; }

        public GetSupplierScorecardQuery(Guid supplierId)
        {
            SupplierId = supplierId;
        }
    }
}
