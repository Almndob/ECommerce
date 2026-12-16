

using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Security;
using ECommerce.Application.Features.Carts.DTOs;
using ECommerce.Domain.Entities;
using System.Security.Cryptography;

namespace ECommerce.Application.Features.Carts
{
    public class CartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IcurrentUserService _currentUserService;
        public CartService(ICartRepository cartRepository, 
                    IcurrentUserService currentUserService)
        {
            _cartRepository = cartRepository;
            _currentUserService = currentUserService;
        }

       
        public async Task<CartResponse> GetCurrentAsync(
             CancellationToken cancellationToken = default)
        {
            var userId = GetRequiredUserId();

            var cart = await _cartRepository.GetByUserIdAsync(
                userId, cancellationToken);

            if (cart is null)
                return new CartResponse();

            return MapToResponse(cart);
        }


        /// <summary>
        /// Adds a product to the authenticated user's cart.
        /// Validates the requested quantity, checks product availability
        /// and stock limits, and updates the cart accordingly.
        /// </summary>
        /// <param name="request">The product ID and quantity to add to the cart.</param>
        /// <returns>The updated cart response.</returns>
        public async Task<CartResponse> AddItemAsync(
            AddCartItemRequest request,
            CancellationToken cancellationToken = default)
        {
            // Get the authenticated user's ID.
            var userId = GetRequiredUserId();

            if (request.Quantity <= 0)
            {
                throw new ValidationException("Quantity must be greater than zero.");
            }

            // Retrieve the user's existing cart or create a new one if it does not exist.
            var cart = await _cartRepository.GetOrCreateAsync(userId, cancellationToken);

            // Retrieve the requested product from the database.
            var product = await _cartRepository.GetProductAsync(
                request.ProductId, cancellationToken);

            // Ensure that the requested product exists.
            if (product is null)
            {
                throw new NotFoundException("Product was not found.");
            }

            if (!product.IsActive)
            {
                throw new ValidationException("The product is not available.");
            }

            // Check whether the product already exists in the user's cart.
            var existingItem = await _cartRepository.GetItemAsync(
                cart.Id, request.ProductId, cancellationToken);

            // Calculate the final quantity after adding the requested amount.
            var finalQuantity = request.Quantity;

            if (existingItem is not null)
            {
                finalQuantity = existingItem.Quantity + request.Quantity;
            }

            if (finalQuantity > product.StockQuantity)
            {
                throw new ValidationException("Requested quantity exceeds available stock.");
            }

            // Add a new cart item if the product is not already in the cart.
            if (existingItem is null)
            {
                await _cartRepository.AddItemAsync(
                    new CartItem
                    {
                        CartId = cart.Id,
                        ProductId = request.ProductId,
                        Quantity = request.Quantity
                    },
                    cancellationToken);
            }
            else
            {
                // Update the quantity of the existing cart item.
                existingItem.Quantity = finalQuantity;
            }

            // Update the cart's last modification timestamp.
            cart.UpdatedUtc = DateTime.UtcNow;

            await _cartRepository.SaveChangesAsync(cancellationToken);

            return await GetCurrentAsync(cancellationToken);
        }

        public async Task<CartResponse> UpdateItemAsync(
     int productId,
     UpdateCartItemRequest request,
     CancellationToken cancellationToken = default)
        {
            // Get the current authenticated user's ID
            var userId = GetRequiredUserId();

            // Get the user's cart
            var cart = await _cartRepository.GetByUserIdAsync(
                userId, cancellationToken);

            if (cart is null)
            {
                throw new NotFoundException("Cart was not found.");
            }

            // Get the item from the cart
            var item = await _cartRepository.GetItemAsync(
                cart.Id, productId, cancellationToken);

            if (item is null)
            {
                throw new NotFoundException("Cart item was not found.");
            }

            // Validate the requested quantity
            if (request.Quantity <= 0)
            {
                throw new ValidationException(
                    "Quantity must be greater than zero.");
            }
            if(request.Quantity > item.Product.StockQuantity)
            {
                throw new ValidationException(
                    "Requst Quntity exceeds available stock");

            }

            // Check whether the product is active
            if (!item.Product.IsActive)
            {
                throw new ValidationException(
                    "This product is not available.");
            }

            // Update the item quantity
            item.Quantity = request.Quantity;
            cart.UpdatedUtc = DateTime.UtcNow;

            await _cartRepository.SaveChangesAsync(cancellationToken);

            return await GetCurrentAsync(cancellationToken);
        }

        public async Task RemoveItemAsync(int productId, CancellationToken cancellationToken = default)
        {
            var userId = GetRequiredUserId();

            var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);

            if (cart is null)
            {
                throw new NotFoundException("Cart was not found.");
            }

            var item = await _cartRepository.GetItemAsync(cart.Id, productId, cancellationToken);

            if( item is null)
            {
                throw new NotFoundException("Cart Item was not Found.");
            }
            _cartRepository.RemoveItem(item);
            cart.UpdatedUtc = DateTime.UtcNow;

            await _cartRepository.SaveChangesAsync(cancellationToken);

        }

        public async Task ClearAsync(CancellationToken cancellationToken = default)
        {
            var userId = GetRequiredUserId();

            var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);

            if (cart is null) return;

            _cartRepository.ClearItem(cart);
            cart.UpdatedUtc = DateTime.UtcNow;
            await _cartRepository.SaveChangesAsync(cancellationToken);
        }


        // Helper Method
        /// <summary>
        /// Gets the authenticated user's ID.
        /// Throws UnauthorizedAccessException if the user is not authenticated
        /// or does not have a valid user ID.
        /// </summary>
        private string GetRequiredUserId()
        {
            if (!_currentUserService.IsAuthenticated ||
                 string.IsNullOrWhiteSpace(_currentUserService.UserId))
            {
                throw new UnauthorizedException(
                    "Authentication is required.");
            }

            return _currentUserService.UserId;
        }

        private static CartResponse MapToResponse(Cart cart)
        {
            var items = cart.Items
                       .Select(item => new CartItemResponse
                       {
                           ProductId = item.ProductId,
                           ProductName = item.Product.Name,
                           UnitPrice = item.Product.Price,
                           Quantity = item.Quantity,
                           SubTatol = item.Product.Price * item.Quantity,
                           AvailableStock = item.Product.StockQuantity
                       }).ToList();

            return new CartResponse
            {
                Id = cart.Id,
                Items = items,
                EstimatedTotal = items.Sum(item => item.SubTatol)
            };


        }

    }
}
