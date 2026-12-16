using ECommerce.Domain.Entities;
namespace ECommerce.Application.Features.Carts
{
    public interface ICartRepository
    {
        Task<Cart?> GetByUserIdAsync(string userId, CancellationToken cancellationToken  = default);

        Task<Cart> GetOrCreateAsync(string userId, CancellationToken cancellationToken = default);

        Task<Product?> GetProductAsync(int  productId, CancellationToken cancellationToken = default);
         
        Task<CartItem?> GetItemAsync(int cartId, int productId, CancellationToken cancellationToken = default);

        Task AddItemAsync(CartItem item, CancellationToken cancellationToken = default);
        void RemoveItem(CartItem item);
        void ClearItem(Cart cart);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);


    }
}
