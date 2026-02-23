using IMTP.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMTP.Application.Features.Suppliers.Queries.GetSupplierScorecard
{
    public class GetSupplierScorecardQueryHandler : IRequestHandler<GetSupplierScorecardQuery, SupplierScorecardDto>
    {
        private readonly IMTPDbContext _context;

        public GetSupplierScorecardQueryHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<SupplierScorecardDto> Handle(GetSupplierScorecardQuery request, CancellationToken cancellationToken)
        {
            var supplier = await _context.Suppliers
                .Include(s => s.PurchaseOrders)
                    .ThenInclude(po => po.Lines)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == request.SupplierId, cancellationToken);

            if (supplier == null)
            {
                throw new Exception($"Supplier with ID {request.SupplierId} not found.");
            }

            var totalOrders = supplier.PurchaseOrders.Count;
            var fulfilledOrders = supplier.PurchaseOrders.Count(po => po.Status == PurchaseOrderStatus.Received);
            var activeDrafts = supplier.PurchaseOrders.Count(po => po.Status == PurchaseOrderStatus.Draft);
            var totalSpend = supplier.PurchaseOrders.SelectMany(po => po.Lines).Sum(l => l.OrderedQuantity * l.UnitCost);

            double reliability = 0;
            if (totalOrders > 0)
            {
                reliability = Math.Round((double)fulfilledOrders / totalOrders * 100, 2);
            }

            return new SupplierScorecardDto
            {
                SupplierId = supplier.Id,
                SupplierName = supplier.Name,
                TotalPurchaseOrders = totalOrders,
                FulfilledOrders = fulfilledOrders,
                ActiveDraftOrders = activeDrafts,
                TotalSpend = totalSpend,
                ReliabilityScore = reliability
            };
        }
    }
}
