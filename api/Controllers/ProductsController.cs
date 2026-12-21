using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ErpApi.Data;
using ErpApi.DTOs.Product;
using ErpApi.DTOs.Common;
using ErpApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace ErpApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly ErpSystemContext _context;

    public ProductsController(ErpSystemContext context)
    {
        _context = context;
    }

    private static decimal CalculateSignedMovement(string movementType, decimal quantity) => movementType switch
    {
        "PurchaseReceipt" => quantity,
        "Return" => quantity,
        "SaleCancel" => quantity,
        "SaleOut" => -quantity,
        "Adjustment" => quantity,
        _ => 0m
    };

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetProducts([FromQuery] ProductQueryParameters queryParams)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .AsQueryable();

        var searchTerm = queryParams.Search;
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearchTerm = searchTerm.Trim().ToLower();
            query = query.Where(p => p.Name!.ToLower().Contains(lowerSearchTerm) || p.Sku!.ToLower().Contains(lowerSearchTerm));
        }

        if (queryParams.CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == queryParams.CategoryId.Value);
        }

        var totalCount = await query.CountAsync();

        var pagedProducts = await query
            .OrderBy(p => p.Id)
            .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .ToListAsync();

        var productIds = pagedProducts.Select(p => p.Id).ToList();
        var movements = await _context.StockMovements
            .Where(m => productIds.Contains(m.ProductId))
            .Select(m => new { m.ProductId, m.MovementType, m.Quantity })
            .ToListAsync();

        var stockMap = movements
            .GroupBy(m => m.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(x => CalculateSignedMovement(x.MovementType, x.Quantity)));

        var items = pagedProducts.Select(p =>
        {
            var currentStock = stockMap.GetValueOrDefault(p.Id, 0m);
            var isCritical = p.MinStockLevel.HasValue && currentStock <= p.MinStockLevel.Value;
            var isOverstock = p.MaxStockLevel.HasValue && p.MaxStockLevel.Value > 0m && currentStock > p.MaxStockLevel.Value;

            return new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Sku = p.Sku,
                SalePrice = p.SalePrice,
                PurchasePrice = p.PurchasePrice,
                MinStockLevel = p.MinStockLevel,
                MaxStockLevel = p.MaxStockLevel,
                CurrentStock = currentStock,
                IsCriticalStock = isCritical,
                IsOverstock = isOverstock,
                Unit = p.Unit,
                IsActive = p.IsActive,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.Name : null,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            };
        }).ToList();

        return Ok(new PagedResult<ProductDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = queryParams.PageNumber,
            PageSize = queryParams.PageSize
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var p = await _context.Products
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p == null)
            return NotFound(new { message = $"{id} ID'li ürün bulunamadı." });

        var movements = await _context.StockMovements
            .Where(m => m.ProductId == id)
            .Select(m => new { m.MovementType, m.Quantity })
            .ToListAsync();

        var currentStock = movements.Sum(x => CalculateSignedMovement(x.MovementType, x.Quantity));

        return Ok(new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Sku = p.Sku,
            SalePrice = p.SalePrice,
            PurchasePrice = p.PurchasePrice,
            MinStockLevel = p.MinStockLevel,
            MaxStockLevel = p.MaxStockLevel,
            CurrentStock = currentStock,
            IsCriticalStock = p.MinStockLevel.HasValue && currentStock <= p.MinStockLevel.Value,
            IsOverstock = p.MaxStockLevel.HasValue && p.MaxStockLevel.Value > 0m && currentStock > p.MaxStockLevel.Value,
            Unit = p.Unit,
            IsActive = p.IsActive,
            CategoryId = p.CategoryId,
            CategoryName = p.Category != null ? p.Category.Name : null,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        });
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
            MaxStockLevel = createDto.MaxStockLevel,
            Unit = createDto.Unit,
            IsActive = createDto.IsActive,
            CategoryId = createDto.CategoryId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return await GetProduct(product.Id) is { Value: { } dto }
            ? CreatedAtAction(nameof(GetProduct), new { id = product.Id }, dto)
            : StatusCode(201);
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
        product.MaxStockLevel = updateDto.MaxStockLevel;
        product.Unit = updateDto.Unit;
        product.IsActive = updateDto.IsActive;
        product.CategoryId = updateDto.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return NotFound(new { message = "Ürün bulunamadı." });

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Ürün başarıyla pasife çekildi (Silinmedi)." });
    }
}