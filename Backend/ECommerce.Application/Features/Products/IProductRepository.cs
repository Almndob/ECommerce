using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Features.Products
{
    public interface IProductRepository
    {
        Task<PagedResult<ProductListItemResponse>> SearchAsync(
            ProductQueryParameters parameters,
            CancellationToken cancellationToken=default);
        Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken=default);
        Task<Product?> GetActiveByIdAsync(int id, CancellationToken cancellationToken=default);
        Task<bool> CategoryExistsAsync(int categoryId, CancellationToken cancellationToken=default);
        Task<bool> ExistsByNamwAsync(string name, int? extudedId = null , CancellationToken cancellationToken=default);
        Task AddAsync(Product product, CancellationToken cancellationToken=default);
        void Remove(Product product);
        Task SaveChangesAsync(CancellationToken cancellationToken=default);
    }
}
