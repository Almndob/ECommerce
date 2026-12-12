using ECommerce.Application.Features.Categories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _dbContext;
        public CategoryRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Category>> GetActiveAsync(CancellationToken cancellationToken= default)
        {
            return await _dbContext.Categories
                        .AsNoTracking()
                        .Where(category => category.IsActive)
                        .ToListAsync(cancellationToken);
        }

        public async Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken= default)
        {
            return await _dbContext.Categories
                        .FirstOrDefaultAsync(category => category.Id == id, cancellationToken);
        }

        /// <summary>
        /// Checks whether a category with the specified name already exists.
        /// Optionally excludes a category by ID, which is useful when updating
        /// an existing category.
        /// </summary>
        public async Task<bool> ExistsByNameAsync(
            string name,
            int? excludedId = null,
            CancellationToken cancellationToken = default)
        {
            var normalizeName = name.Trim().ToLower();

            return await _dbContext.Categories
                .AnyAsync(
                    category =>
                        category.Name.ToLower() == normalizeName &&
                        (!excludedId.HasValue || category.Id != excludedId.Value),
                    cancellationToken
                );
        }


        public async Task AddAsync(
            Category category,
            CancellationToken cancellationtoken = default)
        {
            await _dbContext.Categories.AddAsync(category, cancellationtoken);
        }

        public async Task SaveChangesSAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
