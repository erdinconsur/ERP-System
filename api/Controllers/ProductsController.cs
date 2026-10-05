using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ErpApi.Data;
using ErpApi.DTOs.Product;
using ErpApi.DTOs.Common;
using ErpApi.Models;

namespace ErpApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetProducts([FromQuery] ProductQueryParameters queryParams)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .AsQueryable();

        // 1. Arama (Search) - Ürün adı veya SKU içinde arama
        var searchTerm = queryParams.Search;
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearchTerm = searchTerm.Trim().ToLower();
            query = query.Where(p => p.Name!.ToLower().Contains(lowerSearchTerm) || p.Sku!.ToLower().Contains(lowerSearchTerm));
        }

        // 2. Filtreleme (Filtering) - Belirli bir kategoriye göre süzme
        if (queryParams.CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == queryParams.CategoryId.Value);
        }

        // Toplam kayıt sayısı (Sayfalama hesaplamaları için)
        var totalCount = await query.CountAsync();

        // 3. Sıralama ve Sayfalama
        var products = await query
            .OrderBy(p => p.Id)
            .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Sku = p.Sku,
                SalePrice = p.SalePrice,
                PurchasePrice = p.PurchasePrice,
                MinStockLevel = p.MinStockLevel,
                Unit = p.Unit,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.Name : null,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .ToListAsync();

        var result = new PagedResult<ProductDto>
        {
            Items = products,
            TotalCount = totalCount,
            PageNumber = queryParams.PageNumber,
            PageSize = queryParams.PageSize
        };

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Sku = p.Sku,
                SalePrice = p.SalePrice,
                PurchasePrice = p.PurchasePrice,
                MinStockLevel = p.MinStockLevel,
                Unit = p.Unit,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.Name : null,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .FirstOrDefaultAsync();

        if (product == null)
            return NotFound(new { message = $"{id} ID'li ürün bulunamadı." });

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto createDto)
    {
        var product = new Product
        {
            Name = createDto.Name,
            Sku = createDto.Sku,
            SalePrice = createDto.SalePrice,
            PurchasePrice = createDto.PurchasePrice,
            MinStockLevel = createDto.MinStockLevel,
            Unit = createDto.Unit,
            IsActive = createDto.IsActive,
            CategoryId = createDto.CategoryId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var createdDto = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.Id == product.Id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Sku = p.Sku,
                SalePrice = p.SalePrice,
                PurchasePrice = p.PurchasePrice,
                MinStockLevel = p.MinStockLevel,
                Unit = p.Unit,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.Name : null,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .FirstAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, createdDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto updateDto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return NotFound(new { message = $"{id} ID'li ürün bulunamadı." });

        product.Name = updateDto.Name;
        product.Sku = updateDto.Sku;
        product.SalePrice = updateDto.SalePrice;
        product.PurchasePrice = updateDto.PurchasePrice;
        product.MinStockLevel = updateDto.MinStockLevel;
        product.Unit = updateDto.Unit;
        product.IsActive = updateDto.IsActive;
        product.CategoryId = updateDto.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return NotFound(new { message = $"{id} ID'li ürün bulunamadı." });

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}