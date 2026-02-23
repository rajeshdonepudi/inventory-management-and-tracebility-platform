using IMTP.Domain.Entities;
using IMTP.Domain.Enums;
using Inventory.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class IMTPDbContext : IdentityDbContext<ApplicationUser>
{
    public IMTPDbContext(DbContextOptions<IMTPDbContext> options)
        : base(options)
    {
    }

    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderLine> PurchaseOrderLines => Set<PurchaseOrderLine>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<InventoryLot> InventoryLots => Set<InventoryLot>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();
    public DbSet<InventoryAdjustmentRequest> InventoryAdjustmentRequests
    => Set<InventoryAdjustmentRequest>();
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    public DbSet<SalesOrderItem> SalesOrderItems => Set<SalesOrderItem>();

    public DbSet<ReturnAuthorization> ReturnAuthorizations => Set<ReturnAuthorization>();
    public DbSet<ReturnItem> ReturnItems => Set<ReturnItem>();

    public DbSet<CycleCount> CycleCounts => Set<CycleCount>();
    public DbSet<CycleCountItem> CycleCountItems => Set<CycleCountItem>();

    public DbSet<SystemAlert> SystemAlerts => Set<SystemAlert>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.SKU)
            .IsUnique();

        modelBuilder.Entity<Location>()
            .HasIndex(l => l.Code)
            .IsUnique();

        modelBuilder.Entity<InventoryItem>()
            .HasIndex(i => new { i.ProductId, i.LocationId })
            .IsUnique();

        modelBuilder.Entity<InventoryItem>()
            .Property(i => i.RowVersion)
            .IsRowVersion();

        modelBuilder.Entity<InventoryLot>()
            .HasIndex(l => new { l.InventoryItemId, l.LotNumber });
            
        modelBuilder.Entity<InventoryLot>()
            .HasIndex(l => l.SerialNumber)
            .IsUnique()
            .HasFilter("[SerialNumber] IS NOT NULL"); // Only unique if not null

        modelBuilder.Entity<InventoryLot>()
            .HasOne(l => l.InventoryItem)
            .WithMany(i => i.Lots)
            .HasForeignKey(l => l.InventoryItemId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<InventoryTransaction>()
            .HasIndex(t => t.SourceReferenceId)
            .IsUnique(); // 🔥 Idempotency enforced at DB level

        modelBuilder.Entity<InventoryTransaction>()
            .HasIndex(t => new { t.ProductId, t.LocationId });

        modelBuilder.Entity<InventoryTransaction>()
            .HasIndex(t => t.CreatedAt);

        modelBuilder.Entity<InventoryTransaction>()
            .HasOne(t => t.InventoryItem)
            .WithMany(i => i.Transactions)
            .HasForeignKey(t => t.InventoryItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // Supplier configuration
        modelBuilder.Entity<Supplier>()
            .HasIndex(s => s.Name);

        // Product -> DefaultSupplier (Auto-Reorder)
        modelBuilder.Entity<Product>()
            .HasOne(p => p.DefaultSupplier)
            .WithMany()
            .HasForeignKey(p => p.DefaultSupplierId)
            .OnDelete(DeleteBehavior.SetNull);

        // PurchaseOrder -> Supplier
        modelBuilder.Entity<PurchaseOrder>()
            .HasOne(po => po.Supplier)
            .WithMany(s => s.PurchaseOrders)
            .HasForeignKey(po => po.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        // PurchaseOrderLine -> PurchaseOrder
        modelBuilder.Entity<PurchaseOrderLine>()
            .HasOne(l => l.PurchaseOrder)
            .WithMany(po => po.Lines)
            .HasForeignKey(l => l.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // PurchaseOrderLine -> Product (no cascade delete)
        modelBuilder.Entity<PurchaseOrderLine>()
            .HasOne(l => l.Product)
            .WithMany()
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // PurchaseOrderLine -> Location (no cascade delete)
        modelBuilder.Entity<PurchaseOrderLine>()
            .HasOne(l => l.Location)
            .WithMany()
            .HasForeignKey(l => l.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        // SalesOrder
        modelBuilder.Entity<SalesOrder>()
            .HasIndex(so => so.ExternalOrderId)
            .IsUnique();

        modelBuilder.Entity<SalesOrder>()
            .HasOne(so => so.Customer)
            .WithMany(c => c.SalesOrders)
            .HasForeignKey(so => so.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Customer
        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Name);

        // SalesOrderItem
        modelBuilder.Entity<SalesOrderItem>()
            .HasOne(soi => soi.SalesOrder)
            .WithMany(so => so.Items)
            .HasForeignKey(soi => soi.SalesOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // ReturnAuthorization
        modelBuilder.Entity<ReturnAuthorization>()
            .HasIndex(ra => ra.RmaNumber)
            .IsUnique();

        modelBuilder.Entity<ReturnItem>()
            .HasOne(ri => ri.ReturnAuthorization)
            .WithMany(ra => ra.Items)
            .HasForeignKey(ri => ri.ReturnAuthorizationId)
            .OnDelete(DeleteBehavior.Cascade);

        // CycleCount
        modelBuilder.Entity<CycleCount>()
            .HasIndex(cc => cc.CountReference)
            .IsUnique();

        modelBuilder.Entity<CycleCountItem>()
            .HasOne(cci => cci.CycleCount)
            .WithMany(cc => cc.Items)
            .HasForeignKey(cci => cci.CycleCountId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SystemAlert>()
            .HasIndex(a => a.CreatedAt);
    }
}
