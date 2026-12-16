using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Features.Categories.DTOs;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Categories
{
    public class CategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
            
        }

        public  async Task<List<CategoryResponse>> GetActiveAsync(CancellationToken cancellationToken= default)
        {
            var categories = await _categoryRepository.GetActiveAsync(cancellationToken);
            return categories.Select(MapToResponse).ToList();
        }

        public async Task<CategoryResponse?> GetByIdAsync(int id,
                                            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(id),
                    "Category ID must be greater than zero.");
            }
            var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);


            return category is null ?
                throw new NotFoundException(
                    "Category was not found.") 
                : MapToResponse(category);
        }

        public async Task<CategoryResponse> CreateAsync(
            CreateCategoryRequest request,
            CancellationToken cancellationToken= default)
        {
            var name = request.Name.Trim();
            var exist = await _categoryRepository.ExistsByNameAsync(name, cancellationToken:cancellationToken);
            if (exist)
            {
                throw new ValidationException(
                    "Category name already exists.");
            }
            var category = new Category
            {
                Name = name,
                Description = request.Description,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _categoryRepository.AddAsync(category, cancellationToken);
            await _categoryRepository.SaveChangesSAsync(cancellationToken);
            return MapToResponse(category);
        }

        public async Task<bool> UpdateAsync(
            int id,
            UpdateCategoryRequest request,
            CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                throw new ValidationException(
                    "Category ID must be greater than zero.");
            }


            var category = await _categoryRepository.GetByIdAsync(id, cancellationToken:cancellationToken);
            if (category is null)
            {
                throw new NotFoundException(
                    "Category was not found.");
            }

            var name = request.Name.Trim();

            var exist = await _categoryRepository.ExistsByNameAsync(name,id,cancellationToken:cancellationToken);
            if (exist)
            {
                throw new ValidationException("Category name already exists.");
            }

            category.Name = name;
            category.Description = request.Description?.Trim();
            category.IsActive = request.IsActive;
            category.UpdatedAtUtc = DateTime.UtcNow;
            await _categoryRepository.SaveChangesSAsync(cancellationToken);

            return true;


        }

        // Category Response form
        private static CategoryResponse MapToResponse(Category category)
        {
            return new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAtUtc = category.CreatedAtUtc,
                UpdatedAtUtc = category.UpdatedAtUtc,
            };
        }
    }
    
    
}
