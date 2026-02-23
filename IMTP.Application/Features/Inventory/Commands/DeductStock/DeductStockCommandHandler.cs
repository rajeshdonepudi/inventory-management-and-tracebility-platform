using IMTP.Domain.Enums;
using Inventory.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public class DeductStockCommandHandler
    : IRequestHandler<DeductStockCommand, int>
{
    private readonly IMTPDbContext _context;
    private readonly ILogger<DeductStockCommandHandler> _logger;

    public DeductStockCommandHandler(
        IMTPDbContext context,
        ILogger<DeductStockCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<int> Handle(
        DeductStockCommand request,
        CancellationToken cancellationToken)
    {
        using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        // Idempotency check (inside transaction)
        var existing = await _context.InventoryTransactions
            .FirstOrDefaultAsync(x =>
                x.SourceReferenceId == request.SourceReferenceId,
                cancellationToken);

        if (existing != null)
        {
            await transaction.CommitAsync(cancellationToken);
            return existing.AfterQuantity;
        }

        var inventory = await _context.InventoryItems
            .FirstOrDefaultAsync(x =>
                x.ProductId == request.ProductId &&
                x.LocationId == request.LocationId,
                cancellationToken);

        if (inventory == null)
            throw new Exception("Inventory not found.");

        var beforeQty = inventory.AvailableQuantity;

        if (request.Quantity >= 50)
        {
            var pendingReq = new InventoryAdjustmentRequest
            {
                Id = Guid.NewGuid(),
                ProductId = request.ProductId,
                LocationId = request.LocationId,
                Quantity = -request.Quantity, // Negative because it's a deduction
                Reason = "Auto-generated pending request for large deduction (>50 units).",
                Status = IMTP.Domain.Enums.AdjustmentStatusEnum.Pending,
                RequestedBy = request.SourceSystem ?? "IMTP_System",
                RequestedAt = DateTime.UtcNow
            };
            _context.InventoryAdjustmentRequests.Add(pendingReq);
            await SaveWithRetryAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return beforeQty;
        }

        // 🔒 Domain protected logic
        inventory.Deduct(request.Quantity);
        
        // --- LOT TRACKING LOGIC ---
        InventoryLot? targetLot = null;
        if (!string.IsNullOrWhiteSpace(request.LotNumber))
        {
            await _context.Entry(inventory).Collection(i => i.Lots).LoadAsync(cancellationToken);
            
            targetLot = inventory.Lots.FirstOrDefault(l => l.LotNumber == request.LotNumber);
            if (targetLot == null)
            {
                throw new InvalidOperationException($"Lot {request.LotNumber} not found for this product.");
            }
            if (targetLot.Quantity < request.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock in Lot {request.LotNumber}. Available: {targetLot.Quantity}, Requested: {request.Quantity}");
            }
            
            targetLot.Quantity -= request.Quantity;
        }
        // --------------------------

        var ledger = new InventoryTransaction
        {
            Id = Guid.NewGuid(),
            InventoryItemId = inventory.Id,
            ProductId = request.ProductId,
            LocationId = request.LocationId,
            QuantityChange = -request.Quantity,
            BeforeQuantity = beforeQty,
            AfterQuantity = inventory.AvailableQuantity,
            TransactionType = InventoryTransactionTypeEnum.OrderDeduction,
            SourceReferenceId = request.SourceReferenceId,
            SourceSystem = request.SourceSystem,
            CorrelationId = request.CorrelationId,
            InventoryLotId = targetLot?.Id,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = request.SourceSystem
        };

        _context.InventoryTransactions.Add(ledger);

        await SaveWithRetryAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return inventory.AvailableQuantity;
    }

    private async Task SaveWithRetryAsync(CancellationToken cancellationToken)
    {
        const int maxRetries = 3;

        for (int retry = 0; retry < maxRetries; retry++)
        {
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                return;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (retry == maxRetries - 1)
                    throw;

                _logger.LogWarning("Concurrency conflict detected. Retrying...");

                foreach (var entry in ex.Entries)
                {
                    await entry.ReloadAsync(cancellationToken);
                }
            }
            catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
            {
                _logger.LogInformation("Duplicate request detected.");

                return;
            }
        }
    }

    private bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        return ex.InnerException?.Message.Contains("UNIQUE") == true;
    }
}
