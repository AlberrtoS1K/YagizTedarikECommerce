using CafeSalvador.Api.Models;
using CafeSalvador.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CafeSalvador.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IGenericRepository<Category> repository;

        public CategoriesController(IGenericRepository<Category> repository)
        {
            this.repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var category = await repository.GetAllAsync();
            return Ok(category);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await repository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add([FromBody] Category category)
        {
            await repository.AddAsync(category);
            await repository.SaveChangesAsync();
            return CreatedAtAction(
                nameof(GetById),
                new { id = category.Id }, category
            );
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Category category)
        {
            var existingCategory = await repository.GetByIdAsync(id);
            if (existingCategory is null) return NotFound();
            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;

            repository.Update(existingCategory);
            await repository.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id, [FromServices] IGenericRepository<Product> prorepository)
        {
            var category = await repository.GetByIdAsync(id);
            if (category is null)
            {
                return NotFound();
            }
            var products = await prorepository.GetAllAsync();

            if (products.Any(p => p.CategoryId == id))
            {
                return BadRequest("İçinde ürün bulunan kategori silinemez.");
            }
            repository.Delete(category);
            await repository.SaveChangesAsync();
            return NoContent();
        }


    }
    
}

