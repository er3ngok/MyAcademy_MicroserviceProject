using ECommerce.Catalog.DTOs.CategoryDtos;
using ECommerce.Catalog.Entities;
using ECommerce.Catalog.Repositories.CategoryRepositories;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Catalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(ICategoryRepository _categoryRepository) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return Ok(categories.Adapt<List<ResultCategoryDto>>());
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto createCategoryDto)
        {
            var category = createCategoryDto.Adapt<Category>();
            await _categoryRepository.CreateAsync(category);
            return Created();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return BadRequest("Category not found");

            return Ok(category.Adapt<ResultCategoryDto>());
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateCategoryDto updateCategoryDto)
        {
            var category = await _categoryRepository.GetByIdAsync(updateCategoryDto.Id);
            if (category is null)
                return BadRequest("Category not found");

            category = updateCategoryDto.Adapt<Category>();
            await _categoryRepository.UpdateAsync(category);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category is null)
                return BadRequest("Category not found");

            await _categoryRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
