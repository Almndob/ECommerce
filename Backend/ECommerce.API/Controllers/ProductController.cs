using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Products;
using ECommerce.Application.Features.Products.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _productService;
        public ProductController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductListItemResponse>>>
            GetAll([FromQuery] ProductQueryParameters queryParameters,
            CancellationToken cancellationToken)
        {
            try
            {
                var result =await _productService.SearchAsync(queryParameters, cancellationToken);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }

        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var product = await _productService.GetByIdAsync(id, cancellationToken);
            if(product is null) return NotFound();
            return Ok(product);
        }
        [Authorize(Roles = "Admin")]

        [HttpPost]
        public async Task<ActionResult<ProductResponse>> Create(
            CreateProductRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var product = await _productService.CreateAsync(request, cancellationToken);
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = product.Id },
                    product);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });

            }

        }


        [Authorize(Roles = "Admin")]

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateProductRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var update = await _productService.UpdateAsync(id,request, cancellationToken);
                if (!update)
                {
                    return NotFound();
                }
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });

            }
        }

        [Authorize(Roles = "Admin")]

        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
        {
            var deactivated = await _productService.DeactiveAsync(id, cancellationToken);
            if (!deactivated)
            {
                return NotFound();
            }
            return NoContent();
        }

        [Authorize(Roles = "Admin")]

        [HttpPatch("{id:int}/activate")]
        public async Task<IActionResult> Activate(
            int id,
            CancellationToken cancellationToken)
        {
            var activated = await _productService.ActivateAsync(
                id,
                cancellationToken);

            if (!activated)
                return NotFound();

            return NoContent();
        }
    }
}
