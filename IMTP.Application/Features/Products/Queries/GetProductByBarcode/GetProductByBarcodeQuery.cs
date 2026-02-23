using IMTP.Application.Features.Products.Queries;
using MediatR;

namespace IMTP.Application.Features.Products.Queries.GetProductByBarcode
{
    public class GetProductByBarcodeQuery : IRequest<ProductDto?>
    {
        public string Barcode { get; set; }

        public GetProductByBarcodeQuery(string barcode)
        {
            Barcode = barcode;
        }
    }
}
