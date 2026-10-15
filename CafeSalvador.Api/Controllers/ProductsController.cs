using CafeSalvador.Api.Dtos;
using CafeSalvador.Api.Models;
using CafeSalvador.Api.Models.Data;
using CafeSalvador.Api.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CafeSalvador.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        private readonly IGenericRepository<Category> repository;
        private readonly IGenericRepository<Product> prorepository;

        public ProductsController(IGenericRepository<Category> repository, IGenericRepository<Product> prorepository)
        {
            this.repository = repository;
            this.prorepository = prorepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var product = await prorepository.GetAllAsync();
            var response = product.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId,
                CreatedAtUtc = p.CreatedAtUtc
            }).ToList();
            return Ok(response);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await prorepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            var response = new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                CategoryId = product.CategoryId,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Price = product.Price,
                CreatedAtUtc = product.CreatedAtUtc,
                StockQuantity = product.StockQuantity
            };
            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ProductCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest("Urun adi zorunludur.");
            }
            if (dto.Price < 0)
            {
                return BadRequest("Fiyat sifirdan buyuk olmalidir");
            }
            if (dto.StockQuantity < 0)
            {
                return BadRequest("Stok negatif olamaz");
            }
            var category = await repository.GetByIdAsync(dto.CategoryId);

            if (category is null)
            {
                return BadRequest("Secilen kategori bulunamadi");
            }

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                StockQuantity = dto.StockQuantity,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId

            };


            await prorepository.AddAsync(product);
            await prorepository.SaveChangesAsync();


            var response = new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                StockQuantity = product.StockQuantity,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CreatedAtUtc = product.CreatedAtUtc
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                response);

        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductUpdateDto updateDto)
        {
            var existingProduct = await prorepository.GetByIdAsync(id);
            if (existingProduct is null) return NotFound();



            if (string.IsNullOrWhiteSpace(updateDto.Name))
            {
                return BadRequest("Urun adi zorunludur.");
            }
            if (updateDto.Price < 0)
            {
                return BadRequest("Fiyat sifirdan buyuk olmalidir");
            }
            if (updateDto.StockQuantity < 0)
            {
                return BadRequest("Stok negatif olamaz");
            }
            var category = await repository.GetByIdAsync(updateDto.CategoryId);

            if (category is null)
            {
                return BadRequest("Secilen kategori bulunamadi");
            }


            existingProduct.Name = updateDto.Name;
            existingProduct.Description = updateDto.Description;
            existingProduct.CategoryId = updateDto.CategoryId;
            existingProduct.Price = updateDto.Price;
            existingProduct.StockQuantity = updateDto.StockQuantity;
            existingProduct.ImageUrl = updateDto.ImageUrl;

            prorepository.Update(existingProduct);
            await prorepository.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await prorepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            prorepository.Delete(product);
            await prorepository.SaveChangesAsync();
            return NoContent();
        }
    }
}
