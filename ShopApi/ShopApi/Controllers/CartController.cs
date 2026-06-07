using Microsoft.AspNetCore.Mvc;
using ShopApi.DTOs;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController(ICartService cartService, ILogger<CartController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreateCartResponse>> CreateCart(CancellationToken ct)
    {
        var result = await cartService.CreateCartAsync(ct);
        return Ok(result);
    }

    [HttpGet("{cartId:guid}")]
    public async Task<ActionResult<CartResponse>> GetCart(Guid cartId, CancellationToken ct)
    {
        var cart = await cartService.GetCartAsync(cartId, ct);
        if (cart is null)
            return NotFound();
        return Ok(cart);
    }

    [HttpPost("{cartId:guid}/items")]
    public async Task<ActionResult<CartResponse>> AddItem(
        Guid cartId,
        [FromBody] AddCartItemDto dto,
        CancellationToken ct)
    {
        var cart = await cartService.AddItemAsync(cartId, dto, ct);
        if (cart is null)
            return NotFound();
        return Ok(cart);
    }

    [HttpPatch("{cartId:guid}/items/{productId:guid}")]
    public async Task<ActionResult<CartResponse>> UpdateItem(
        Guid cartId,
        Guid productId,
        [FromBody] UpdateCartItemDto dto,
        CancellationToken ct)
    {
        var cart = await cartService.UpdateItemAsync(cartId, productId, dto, ct);
        if (cart is null)
            return NotFound();
        return Ok(cart);
    }

    [HttpDelete("{cartId:guid}/items/{productId:guid}")]
    public async Task<ActionResult<CartResponse>> RemoveItem(
        Guid cartId,
        Guid productId,
        CancellationToken ct)
    {
        var cart = await cartService.RemoveItemAsync(cartId, productId, ct);
        if (cart is null)
            return NotFound();
        return Ok(cart);
    }
}
