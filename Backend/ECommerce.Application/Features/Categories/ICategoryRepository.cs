using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Features.Categories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetActiveAsync(CancellationToken cancellationToken=default);

        Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken=default);

        Task<bool> ExistsByNameAsync(
            string name,
            int? excludedId = null,
            CancellationToken cancellationToken=default);

        Task AddAsync(Category category, CancellationToken cancellationToken=default);
         
        Task SaveChangesSAsync(CancellationToken cancellationToken=default);
    }
}
