using MediatR;

namespace IMTP.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductCommand : IRequest<Guid>
    {
        public string Name { get; }
        public string SKU { get; }
        public string? Barcode { get; }
        public string CreatedBy { get; }

        public CreateProductCommand(string name, string sku, string? barcode, string createdBy)
        {
            Name = name;
            SKU = sku;
            Barcode = barcode;
            CreatedBy = createdBy;
        }
    }
}
