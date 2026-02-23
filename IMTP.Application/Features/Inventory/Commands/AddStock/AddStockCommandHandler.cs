using IMTP.Domain.Enums;
using Inventory.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public class AddStockCommandHandler
    : IRequestHandler<AddStockCommand, int>
{
    private readonly IMTPDbContext _context;
    private readonly ILogger<AddStockCommandHandler> _logger;

    public AddStockCommandHandler(
        IMTPDbContext context,
        ILogger<AddStockCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<int> Handle(
        AddStockCommand request,
        CancellationToken cancellationToken)
    {
        using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        // 🔥 Idempotency check inside transaction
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
        {
            var productExists = await _context.Products.AnyAsync(p => p.Id == request.ProductId, cancellationToken);
            if (!productExists) throw new Exception($"Product with ID {request.ProductId} does not exist.");
            
            var locationExists = await _context.Locations.AnyAsync(l => l.Id == request.LocationId, cancellationToken);
            if (!locationExists) throw new Exception($"Location with ID {request.LocationId} does not exist.");

            inventory = new InventoryItem
            {
                Id = Guid.NewGuid(),
                ProductId = request.ProductId,
                LocationId = request.LocationId,
            };
            _context.InventoryItems.Add(inventory);
        }

        // --- LOT TRACKING LOGIC ---
        InventoryLot? targetLot = null;
        if (!string.IsNullOrWhiteSpace(request.LotNumber) || !string.IsNullOrWhiteSpace(request.SerialNumber))
        {
            // If the item already existed, we need to load its lots into the tracking context
            if (inventory.Id != Guid.Empty && !inventory.Lots.Any())
            {
                await _context.Entry(inventory).Collection(i => i.Lots).LoadAsync(cancellationToken);
            }

            // Uniqueness check for Serial Number
            if (!string.IsNullOrWhiteSpace(request.SerialNumber))
            {
                var serialExists = await _context.InventoryLots
                    .AnyAsync(l => l.SerialNumber == request.SerialNumber, cancellationToken);
                
                if (serialExists) throw new InvalidOperationException($"Serial Number {request.SerialNumber} already exists in the system.");
            }

            // Find existing lot or create new
            targetLot = inventory.Lots.FirstOrDefault(l => 
                (string.IsNullOrWhiteSpace(request.LotNumber) || l.LotNumber == request.LotNumber) &&
                (string.IsNullOrWhiteSpace(request.SerialNumber) || l.SerialNumber == request.SerialNumber)
            );

            if (targetLot == null)
            {
                targetLot = new InventoryLot
                {
                    Id = Guid.NewGuid(),
                    InventoryItemId = inventory.Id,
                    LotNumber = request.LotNumber,
                    SerialNumber = request.SerialNumber,
                    Quantity = request.Quantity,
                    ExpiryDate = request.ExpiryDate,
                    ManufactureDate = request.ManufactureDate
                };
                inventory.Lots.Add(targetLot);
            }
            else
            {
                targetLot.Quantity += request.Quantity;
            }
        }
        // --------------------------

        var beforeQty = inventory.AvailableQuantity;

        if (request.Quantity >= 50)
        {
            var pendingReq = new InventoryAdjustmentRequest
            {
                Id = Guid.NewGuid(),
                ProductId = request.ProductId,
                LocationId = request.LocationId,
                Quantity = request.Quantity,
                Reason = "Auto-generated pending request for large adjustment (>50 units).",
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
        inventory.Add(request.Quantity);

        var ledger = new InventoryTransaction
        {
            Id = Guid.NewGuid(),
            InventoryItemId = inventory.Id,
            ProductId = request.ProductId,
            LocationId = request.LocationId,
            QuantityChange = request.Quantity,
            BeforeQuantity = beforeQty,
            AfterQuantity = inventory.AvailableQuantity,
            TransactionType = InventoryTransactionTypeEnum.ReturnAddition,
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
        }
    }
}

