using System.Security.Claims;
using IMTP.Application.Features.Products.Commands.CreateLocation;
using IMTP.Application.Features.Products.Commands.CreateProduct;
using IMTP.Application.Features.Products.Queries.GetLocations;
using IMTP.Application.Features.Products.Queries.GetProducts;
using IMTP.Contracts.Requests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMTP.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private string CurrentUser =>
        User.FindFirstValue(ClaimTypes.Email)
        ?? User.FindFirstValue(ClaimTypes.Name)
        ?? "system";

    // ── Products ───────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var result = await _mediator.Send(new GetProductsQuery());
        return Ok(result);
    }

    [HttpGet("barcode/{barcode}")]
    public async Task<IActionResult> GetProductByBarcode(string barcode)
    {
        var result = await _mediator.Send(new IMTP.Application.Features.Products.Queries.GetProductByBarcode.GetProductByBarcodeQuery(barcode));
        if (result == null) return NotFound(new { Message = "Product with this barcode not found." });
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
    {
        var id = await _mediator.Send(
            new CreateProductCommand(request.Name, request.SKU, request.Barcode, CurrentUser));
        return Ok(new { Id = id, Message = "Product created successfully." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(Guid id)
    {
        var success = await _mediator.Send(new IMTP.Application.Features.Products.Commands.DeleteProduct.DeleteProductCommand(id));
        if (!success) return NotFound(new { Message = "Product not found." });
        return Ok(new { Message = "Product deleted successfully." });
    }

    [HttpPost("delete-bulk")]
    public async Task<IActionResult> BulkDeleteProducts([FromBody] List<Guid> ids)
    {
        if (ids == null || !ids.Any()) return BadRequest(new { Message = "No product IDs provided for deletion." });
        
        var success = await _mediator.Send(new IMTP.Application.Features.Products.Commands.BulkDeleteProducts.BulkDeleteProductsCommand(ids));
        
        if (!success) return NotFound(new { Message = "No matching products found." });
        return Ok(new { Message = "Products deleted successfully." });
    }

    // ── Locations ──────────────────────────────────────────────

    [HttpGet("/api/locations")]
    public async Task<IActionResult> GetLocations()
    {
        var result = await _mediator.Send(new GetLocationsQuery());
        return Ok(result);
    }

    [HttpPost("/api/locations")]
    public async Task<IActionResult> CreateLocation([FromBody] CreateLocationRequest request)
    {
        var id = await _mediator.Send(
            new CreateLocationCommand(request.Name, request.Code, CurrentUser));
        return Ok(new { Id = id, Message = "Location created successfully." });
    }
}
