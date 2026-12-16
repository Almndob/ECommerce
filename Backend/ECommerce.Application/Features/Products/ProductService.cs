
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.Products
{
    public class ProductService
    {
        private readonly IProductRepository _repository;
        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<ProductListItemResponse>> SearchAsync(
                ProductQueryParameters parameters,
                CancellationToken cancellationToken = default)
        {
            NormalizeParameters(parameters);
           if(parameters.MinPrice.HasValue 
              && parameters.MaxPrice.HasValue
              && parameters.MinPrice > parameters.MaxPrice)
            {
                throw new ValidationException("Minimun price cannot be greater than Maximun Price");
            }

           return await _repository.SearchAsync(parameters, cancellationToken);
        }

        public async Task<ProductResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _repository.GetByIdAsync(id, cancellationToken);

            return product is null ? null : MapToResponse(product);
        }

        public async Task<ProductResponse> CreateAsync(
            CreateProductRequest request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                throw new ValidationException("Product name is required.");

            }
            ValidatePriceAndStock(request.Price, request.StockQuantity);


            var name = request.Name.Trim();
            // check Category exists
            var categoryExists = await _repository.CategoryExistsAsync(request.CategoryId, cancellationToken);

            if (!categoryExists)
            {
                throw new ValidationException("Category does not exist or is inActive.");
            }

            // check Product exists

            var productExist = await _repository.ExistsByNamwAsync(name, cancellationToken:cancellationToken);
            if (productExist)
            {
                throw new ValidationException("Product aleardy exist.");
            }

            var product = new Product
            {
                Name = name,
                Description = request.Description?.Trim(),
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CategoryId = request.CategoryId
            };

            await _repository.AddAsync(product, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            var productSaved = await _repository.GetActiveByIdAsync(product.Id, cancellationToken);

            return productSaved is null ?
                throw new InvalidOperationException("Product was not found after creation.")
                : MapToResponse(productSaved);
        }

        public async Task<bool> UpdateAsync(
            int id,
            UpdateProductRequest request,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                throw new ValidationException("Invalid product ID.");

            }

            ValidatePriceAndStock(request.Price, request.StockQuantity);

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                throw new ValidationException("Product name is required.");

            }
            var product = await _repository.GetByIdAsync(id, cancellationToken);

            if (product is null) return false;
            var name = request.Name.Trim();
            var categoryExist = await _repository.CategoryExistsAsync(id, cancellationToken);
            if (!categoryExist)
            {
                throw new ValidationException("Category does not exist or is InActive.");
            }
            product.Name = name;
            product.Description = request.Description?.Trim();
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;
            product.IsActive = request.IsActive;
            product.CategoryId = request.CategoryId;
            product.UpdatedAtUtc = DateTime.UtcNow;
            await _repository.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeactiveAsync(int id , CancellationToken cancellationToken = default)
        {
            var product = await _repository.GetActiveByIdAsync(id, cancellationToken);
            if(product is null) return false;
            product.IsActive = false;
            product.UpdatedAtUtc = DateTime.UtcNow;
            await _repository.SaveChangesAsync(cancellationToken);
            return true;
        }

            public async Task<bool> ActivateAsync(
                int id,
                CancellationToken cancellationToken = default)
            {
                var product = await _repository.GetByIdAsync(
                    id,
                    cancellationToken);

                if (product is null)
                    return false;

                if (product.IsActive)
                    return false;

                product.IsActive = true;
                product.UpdatedAtUtc = DateTime.UtcNow;

                await _repository.SaveChangesAsync(cancellationToken);

                return true;
            }








        private static void  ValidatePriceAndStock(
            decimal price,
            int stock)
        {
            if(price < 0)
            {
                throw new 
                    ValidationException("Price must be greater than zero.");
            }
            if(stock < 0)
            {
                throw new ValidationException("Stock quantity cannot be negative.");
            }
        }

        private static void NormalizeParameters(ProductQueryParameters parameters)
        {
            if(parameters.Page < 1)
            {
                parameters.Page = 1;
            }
            if(parameters.PageSize < 1)
            {
                parameters.PageSize = 10;
            }
            if(parameters.PageSize > 100)
            {
                parameters.PageSize = 100;
            }
            if(parameters.MinPrice  < 0)
            {
                parameters.MinPrice = 0;
            }
            if(parameters.MaxPrice < 0)
            {
                parameters.MaxPrice = null;
            }
        }

        private static ProductResponse MapToResponse(Product product)
        {
            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                IsActive = product.IsActive,
                CategoryId = product.CategoryId,
               // CategoryName = product.Category.Name,
                CreatedAtUtc = product.CreatedAtUtc,
                UpdatedAtUtc = product.UpdatedAtUtc,
            };
        }
    }
}
