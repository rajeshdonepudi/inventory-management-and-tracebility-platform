namespace IMTP.Contracts.Requests
{
    public class CreateProductRequest
    {
        public string Name { get; set; } = default!;
        public string SKU { get; set; } = default!;
        public string? Barcode { get; set; }
    }

    public class CreateLocationRequest
    {
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;
    }
}
