
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Products;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _dbContext;

        public ProductRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Add new product
        public async Task AddAsync(
            Product product,
            CancellationToken cancellationToken = default)
        {
            await _dbContext.Products.AddAsync(product, cancellationToken);
        }

        // Check if category exists
        public async Task<bool> CategoryExistsAsync(
            int categoryId,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Categories
                .AnyAsync(category => category.Id == categoryId,
                    cancellationToken);
        }

        // Check if product name already exists
        public async Task<bool> ExistsByNamwAsync(
            string name,
            int? extudedId = null,
            CancellationToken cancellationToken = default)
        {
            var normalizedName = name.Trim().ToLower();

            return await _dbContext.Products
                .AnyAsync(product =>
                    product.Name.ToLower() == normalizedName &&
                    (!extudedId.HasValue ||
                     product.Id != extudedId.Value),
                    cancellationToken);
        }

        // Get active product by ID
        public async Task<Product?> GetActiveByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Products
                .FirstOrDefaultAsync(
                    product => product.Id == id && product.IsActive,
                    cancellationToken);
        }

        // Get product by ID regardless of its status
        public async Task<Product?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Products
                .FirstOrDefaultAsync(
                    product => product.Id == id,
                    cancellationToken);
        }

        // Remove product
        public void Remove(Product product)
        {
            _dbContext.Products.Remove(product);
        }

        // Save changes
        public async Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        // Search products with filtering and pagination
        public async Task<PagedResult<ProductListItemResponse>> SearchAsync(
            ProductQueryParameters parameters,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Products
                .AsNoTracking()
                .Where(product => product.IsActive)
                .AsQueryable();

            // Search by product name
            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                var search = parameters.Search.Trim();

                query = query.Where(product =>
                    EF.Functions.Like(product.Name, $"%{search}%"));
            }

            // Filter by category
            if (parameters.CategoryId.HasValue)
            {
                query = query.Where(product =>
                    product.CategoryId == parameters.CategoryId.Value);
            }

            // Filter by minimum price
            if (parameters.MinPrice.HasValue)
            {
                query = query.Where(product =>
                    product.Price >= parameters.MinPrice.Value);
            }

            // Filter by maximum price
            if (parameters.MaxPrice.HasValue)
            {
                query = query.Where(product =>
                    product.Price <= parameters.MaxPrice.Value);
            }

            // Filter products in stock
            if (parameters.InStockOnly == true)
            {
                query = query.Where(product =>
                    product.StockQuantity > 0);
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync(cancellationToken);

            // Apply sorting and pagination
            var items = await query
                .OrderBy(product => product.Name)
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .Select(product => new ProductListItemResponse
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    StockQuantity = product.StockQuantity,
                    IsAvailable = product.StockQuantity > 0,
                    CategoryId = product.CategoryId,
                    CategoryName = product.Category.Name
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<ProductListItemResponse>
            {
                Items = items,
                PageNumber = parameters.Page,
                PageSize = parameters.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
