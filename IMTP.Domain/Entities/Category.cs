namespace Inventory.Domain.Entities
{
    public class Category
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public string? ColorHex { get; set; }  // e.g. "#3b82f6" for UI badge color

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
