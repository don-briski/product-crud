using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Product_crud.DTO;
using Product_crud.Interface;
using Product_crud.Models;
using Product_crud.Repository;

namespace Product_crud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductController> _logger;

        public ProductController(IProductRepository productRepository, ILogger<ProductController> logger)
        {
            _productRepository = productRepository;
            _logger = logger;
        }


        // fetch all products
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PageResult<ProductResponseDto>>> GetAllProducts([FromQuery] ProductFilterParams filterParams)
        {
            _logger.LogInformation("Getting products with filters");
            var products = await _productRepository.GetAllAsync(filterParams);

            var response = new PageResult<ProductResponseDto>
            {
                Data = products.Data.Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    CreatedAt = p.createdAt
                }).ToList(),
                PageNumebr = products.PageNumebr,
                PageSize = products.PageSize,
                TotalRecords = products.TotalRecords,
                TotalPages = products.TotalPages,
                // HasNext = products.HasNext,
                // HasPrevious = products.HasPrevious
            };


            // var response = products.Select(p => new ProductResponseDto
            // {
            //     Id = p.Id,
            //     Name = p.Name,
            //     Description = p.Description,
            //     Price = p.Price,
            //     Stock = p.Stock,
            //     CreatedAt = p.createdAt
            // });



            return Ok(new
            {
                message = "success",
                data = response
            });
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductResponseDto>> GetProductById(int id)
        {
            _logger.LogInformation($"Getting product with ID: {id}");
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                _logger.LogWarning($"Product with ID: {id} not found");
                return NotFound(new { message = "Product not found" });
            }

            var response = new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                CreatedAt = product.createdAt
            };

            return Ok(new { message = "success", data = response });
        }

        [HttpPost("create-product")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductResponseDto>> CreateProduct([FromBody] CreateProductDTO createProductDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("creating a new product {Name} {Price}", createProductDTO.Name, createProductDTO.Price);
            var product = new ProductModel
            {
                Name = createProductDTO.Name,
                Description = createProductDTO.Description,
                Price = createProductDTO.Price,
                Stock = createProductDTO.Stock
            };

            var createProduct = await _productRepository.CreateAsync(product);
            var response = new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                CreatedAt = product.createdAt
            };
            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, new { message = "success", data = response });
        }

        [HttpPut("id")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductResponseDto>> UpdateProduct(int id, [FromBody] UpdateProductDTO updateProductDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Updating product with ID: {id}", id);
            var updateProduct = new ProductModel
            {
                Name = updateProductDTO.Name,
                Description = updateProductDTO.Description,
                Price = updateProductDTO.Price,
                Stock = updateProductDTO.Stock
            };

            var product = await _productRepository.UpdateAsync(id, updateProduct);
            if (product == null)
            {
                _logger.LogWarning($"Product with ID: {id} not found for update");
                return NotFound(new { message = "Product not found" });
            }

            var response = new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                CreatedAt = product.createdAt
            };

            return Ok(new { message = "success", data = response });
        }

        [HttpDelete("id")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            _logger.LogInformation("$deleting product with ID: {id}", id);

            var deletedProduct = await _productRepository.DeleteAsync(id);
            if (!deletedProduct)
            {
                _logger.LogInformation("$Product with ID: {id} not found", id);
                return NotFound(new { message = "$Product with ID: {id} not found" });
            }

            return Ok(new { message = "product deleted successfully" });
        }

    }

}

