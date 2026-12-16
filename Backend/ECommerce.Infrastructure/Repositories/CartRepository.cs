using ECommerce.Application.Features.Carts;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace ECommerce.Infrastructure.Repositories
{
    public class CartRepository: ICartRepository
    {
        private readonly AppDbContext _appDbContext;
        public CartRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<Cart?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _appDbContext.Carts
                        .Include(cart => cart.Items)
                        .ThenInclude(item => item.Product)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(cart => cart.UserId == userId);

        }

        public async Task<Cart> GetOrCreateAsync(string userId, CancellationToken cancellationToken = default)
        {
            var cart = await _appDbContext.Carts
                        .Include(cart => cart.Items)
                        .ThenInclude(item => item.Product)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(cart => cart.UserId == userId);

            // Return a cart if  exist
            if(cart is not null)
            {
                return cart;
            }

            // create a cart if it does not exist and return it
            cart = new Cart
            {
                UserId = userId,
                CreatedUtc = DateTime.UtcNow
            };

            await _appDbContext.Carts.AddAsync(cart, cancellationToken);
            await _appDbContext.SaveChangesAsync(cancellationToken);
            return cart;
        }

        public async Task<Product?> GetProductAsync(int productId, CancellationToken cancellationToken = default)
        {
            return await _appDbContext.Products
                                      .FirstOrDefaultAsync(
                                        product => product.Id == productId,
                                        cancellationToken:cancellationToken);
        }

        public async Task<CartItem?> GetItemAsync(int cartId, int productId, CancellationToken cancellationToken = default)
        {
            return await _appDbContext.CartItems
                                .Include(item => item.Product)
                                .FirstOrDefaultAsync(
                                 item => item.CartId == cartId &&
                                 item.ProductId == productId, cancellationToken);
        }

        public async Task AddItemAsync( CartItem item , CancellationToken cancellationToken = default)
        {
            await _appDbContext.CartItems.AddAsync(item, cancellationToken);
        }

        public void RemoveItem(CartItem item)
        {
            _appDbContext.CartItems.Remove(item);
        }
         
        public void ClearItem(Cart cart)
        {
            _appDbContext.CartItems.RemoveRange(cart.Items);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _appDbContext.SaveChangesAsync(cancellationToken);
        }
        
        
    }
}
