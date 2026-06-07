using Microsoft.AspNetCore.Mvc;
using ShopApi.DTOs;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService, ILogger<ProductsController> logger) : ControllerBase
{
    [HttpGet("search")]
    public async Task<ActionResult<PagedResult<ProductResponse>>> Search(
        [FromQuery] string? q,
        [FromQuery] Guid? categoryId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? sort,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (q is not null && q.Trim().Length < 2)
            return ValidationProblem("Query must be at least 2 characters.");

        var query = new ProductSearchQuery(q, categoryId, minPrice, maxPrice, sort, page, pageSize);
        var result = await productService.SearchAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> GetById(Guid id, CancellationToken ct)
    {
        var product = await productService.GetByIdAsync(id, ct);
        if (product is null)
            return NotFound();
        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(
        [FromBody] CreateProductDto dto,
        [FromHeader(Name = "X-Admin")] string? adminHeader,
        CancellationToken ct = default)
    {
        if (adminHeader != "true")
            return Forbid();

        var product = await productService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> Update(
        Guid id,
        [FromBody] UpdateProductDto dto,
        [FromHeader(Name = "X-Admin")] string? adminHeader,
        CancellationToken ct = default)
    {
        if (adminHeader != "true")
            return Forbid();

        var updated = await productService.UpdateAsync(id, dto, ct);
        if (updated is null)
            return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(
        Guid id,
        [FromHeader(Name = "X-Admin")] string? adminHeader,
        CancellationToken ct = default)
    {
        if (adminHeader != "true")
            return Forbid();

        var deleted = await productService.DeleteAsync(id, ct);
        if (!deleted)
            return NotFound();
        return NoContent();
    }
}
