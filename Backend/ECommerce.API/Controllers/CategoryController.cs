using Microsoft.AspNetCore.Authorization;
using ECommerce.Application.Features.Categories;
using ECommerce.Application.Features.Categories.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _categoryService;

        public CategoryController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: api/Category
        [HttpGet]
        public async Task<ActionResult<List<CategoryResponse>>> GetAll(
            CancellationToken cancellationToken = default)
        {
            var categories = await _categoryService.GetActiveAsync(cancellationToken);

            return Ok(categories);
        }

        // GET: api/Category/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CategoryResponse>> GetById(
            int id,
            CancellationToken cancellationToken = default)
        {
            var category = await _categoryService.GetByIdAsync(
                id, cancellationToken);

            if (category is null)
            {
                return NotFound(new
                {
                    message = "Category does not exist."
                });
            }

            return Ok(category);
        }

        // POST: api/Category
       // [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<CategoryResponse>> Create(
            [FromBody] CreateCategoryRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var category = await _categoryService.CreateAsync(
                    request, cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = category.Id },
                    category);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/Category/5
       // [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateCategoryRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _categoryService.UpdateAsync(
                    id, request, cancellationToken);

                if (!result)
                {
                    return NotFound(new
                    {
                        message = "Category does not exist."
                    });
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
