using IMTP.Domain.Common;

namespace Inventory.Domain.Entities;

public class Location : BaseEntity
{
    public Guid Id { get; set; }

    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;

    public ICollection<InventoryItem> InventoryItems { get; set; }
        = new List<InventoryItem>();
}
