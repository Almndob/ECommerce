
using ECommerce.Application.Features.Carts;
using ECommerce.Application.Features.Carts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class CartController : ControllerBase
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        // GET: api/Cart
        // Get the current user's cart.
        [HttpGet]
        public async Task<IActionResult> GetCurrent(
            CancellationToken cancellationToken)
        {
            var result = await _cartService.GetCurrentAsync(
                cancellationToken);

            return Ok(result);
        }

        // POST: api/Cart/items
        // Add a product to the current user's cart.
        [HttpPost("items")]
        public async Task<IActionResult> AddItem(
            [FromBody] AddCartItemRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _cartService.AddItemAsync(
                request, cancellationToken);

            return Ok(result);
        }

        // PUT: api/Cart/items/{productId}
        // Update the quantity of a product in the cart.
        [HttpPut("items/{productId:int}")]
        public async Task<IActionResult> UpdateItem(
            int productId,
            [FromBody] UpdateCartItemRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _cartService.UpdateItemAsync(
                productId, request, cancellationToken);

            return Ok(result);
        }

        // DELETE: api/Cart/items/{productId}
        [HttpDelete("items/{productId:int}")]
        public async Task<IActionResult> RemoveItem(
            int productId,
            CancellationToken cancellationToken)
        {
            await _cartService.RemoveItemAsync(
                productId, cancellationToken);

            return NoContent();
        }

        // DELETE: api/Cart/items
        // Remove all products from the current user's cart.
        [HttpDelete("items")]
        public async Task<IActionResult> ClearCart(
            CancellationToken cancellationToken)
        {
            await _cartService.ClearAsync(cancellationToken);

            return NoContent();
        }
    }
}
