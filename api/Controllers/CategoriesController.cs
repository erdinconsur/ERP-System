using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ErpApi.DTOs.Category;
using ErpApi.Models;
using ErpApi.Data;

namespace ErpApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ErpDbContext _context;

    public CategoriesController(ErpDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
    {
        var categories = await _context.Kategorilers
            .AsNoTracking()
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Ad,
                ProductCount = c.Urunlers.Count
            })
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryDto>> GetCategory(int id)
    {
        var category = await _context.Kategorilers
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Ad,
                ProductCount = c.Urunlers.Count
            })
            .FirstOrDefaultAsync();

        if (category == null)
            return NotFound(new { message = $"{id} ID'li kategori bulunamadı." });

        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> CreateCategory(CreateCategoryDto createDto)
    {
        var category = new Kategoriler
        {
            Ad = createDto.Name,
            Tur = "Mamul" // Gerekirse DTO'ya ekleyip dinamik alabilirsin
        };

        _context.Kategorilers.Add(category);
        await _context.SaveChangesAsync();

        var createdDto = new CategoryDto
        {
            Id = category.Id,
            Name = category.Ad,
            ProductCount = 0
        };

        return CreatedAtAction(nameof(GetCategory), new { id = createdDto.Id }, createdDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategory(int id, UpdateCategoryDto updateDto)
    {
        var category = await _context.Kategorilers.FindAsync(id);
        if (category == null)
            return NotFound(new { message = $"{id} ID'li kategori bulunamadı." });

        category.Ad = updateDto.Name;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Kategorilers
            .Include(c => c.Urunlers)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
            return NotFound(new { message = $"{id} ID'li kategori bulunamadı." });

        if (category.Urunlers.Any())
            return BadRequest(new { message = "Bu kategoriye bağlı ürünler olduğu için kategori silinemez!" });

        _context.Kategorilers.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}