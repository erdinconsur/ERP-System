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
    private readonly ErpDbContext _context;

    public ProductsController(ErpDbContext context)
    {
        _context = context;
    }

    private static decimal CalculateSignedMovement(string? movementType, decimal quantity, string? referenceType = null)
    {
        var type = (movementType ?? string.Empty).Trim().ToLowerInvariant();
        var refType = (referenceType ?? string.Empty).Trim().ToLowerInvariant();

        return type switch
        {
            "purchasereceipt" or "return" or "salecancel" or "in" or
            "giris" or "alimgiris" or "iade" or "satisiptal" or "uretim" or "uretim_giris" or "uretim_cikis_iptal" => Math.Abs(quantity),
            "saleout" or "out" or
            "cikis" or "satiscikis" or "fire" or "zayi" => -Math.Abs(quantity),
            "adjustment" or "sayim" or "duzeltme" => quantity,
            _ when refType is "purchaseorder" or "satin_alma" or "satin_alma_siparisi" => Math.Abs(quantity),
            _ when refType is "salesorder" or "satis" or "satis_siparisi" => -Math.Abs(quantity),
            _ => 0m
        };
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetProducts([FromQuery] ProductQueryParameters queryParams)
    {
        var query = _context.Urunlers
            .Include(p => p.Kategori)
            .Include(p => p.Birim)
            .AsQueryable();

        var searchTerm = queryParams.Search;
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lowerSearchTerm = searchTerm.Trim().ToLower();
            query = query.Where(p => p.Ad.ToLower().Contains(lowerSearchTerm) || p.StokKodu.ToLower().Contains(lowerSearchTerm));
        }

        if (queryParams.CategoryId.HasValue)
        {
            query = query.Where(p => p.KategoriId == queryParams.CategoryId.Value);
        }

        var totalCount = await query.CountAsync();

        var pagedProducts = await query
            .OrderBy(p => p.Id)
            .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .ToListAsync();

        var productIds = pagedProducts.Select(p => p.Id).ToList();
        var movements = await _context.StokHareketleris
            .Where(m => productIds.Contains(m.UrunId))
            .Select(m => new { m.UrunId, m.HareketTipi, m.ReferansTipi, m.Miktar })
            .ToListAsync();

        var stockMap = movements
            .GroupBy(m => m.UrunId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(x => CalculateSignedMovement(x.HareketTipi, x.Miktar, x.ReferansTipi)));

        var items = pagedProducts.Select(p =>
        {
            var currentStock = stockMap.GetValueOrDefault(p.Id, 0m);
            var isCritical = currentStock <= p.MinStok;
            var unitLabel = !string.IsNullOrWhiteSpace(p.Birim?.Kod)
                ? p.Birim.Kod
                : (!string.IsNullOrWhiteSpace(p.Birim?.Ad) ? p.Birim.Ad : p.BirimId.ToString());

            return new ProductDto
            {
                Id = p.Id,
                Name = p.Ad,
                Sku = p.StokKodu,
                SalePrice = p.SatisFiyati,
                PurchasePrice = p.AlisFiyati,
                MinStockLevel = p.MinStok,
                MaxStockLevel = null,
                CurrentStock = currentStock,
                IsCriticalStock = isCritical,
                IsOverstock = false,
                Unit = unitLabel,
                IsActive = p.AktifMi ?? true,
                CategoryId = p.KategoriId,
                CategoryName = p.Kategori != null ? p.Kategori.Ad : null,
                CreatedAt = p.OlusturmaTr,
                UpdatedAt = p.GuncellemeTr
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
        var p = await _context.Urunlers
            .Include(x => x.Kategori)
            .Include(x => x.Birim)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p == null)
            return NotFound(new { message = $"{id} ID'li ürün bulunamadı." });

        var movements = await _context.StokHareketleris
            .Where(m => m.UrunId == id)
            .Select(m => new { m.HareketTipi, m.ReferansTipi, m.Miktar })
            .ToListAsync();

        var currentStock = movements.Sum(x => CalculateSignedMovement(x.HareketTipi, x.Miktar, x.ReferansTipi));
        var unitLabel = !string.IsNullOrWhiteSpace(p.Birim?.Kod)
            ? p.Birim.Kod
            : (!string.IsNullOrWhiteSpace(p.Birim?.Ad) ? p.Birim.Ad : p.BirimId.ToString());

        return Ok(new ProductDto
        {
            Id = p.Id,
            Name = p.Ad,
            Sku = p.StokKodu,
            SalePrice = p.SatisFiyati,
            PurchasePrice = p.AlisFiyati,
            MinStockLevel = p.MinStok,
            MaxStockLevel = null,
            CurrentStock = currentStock,
            IsCriticalStock = currentStock <= p.MinStok,
            IsOverstock = false,
            Unit = unitLabel,
            IsActive = p.AktifMi ?? true,
            CategoryId = p.KategoriId,
            CategoryName = p.Kategori != null ? p.Kategori.Ad : null,
            CreatedAt = p.OlusturmaTr,
            UpdatedAt = p.GuncellemeTr
        });
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto createDto)
    {
        var now = DateTime.UtcNow;
        var product = new Urunler
        {
            Ad = createDto.Name,
            StokKodu = createDto.Sku,
            UrunTipi = "Ticari",
            BirimId = 1,
            SatisFiyati = createDto.SalePrice,
            AlisFiyati = createDto.PurchasePrice,
            MinStok = createDto.MinStockLevel,
            AktifMi = createDto.IsActive,
            KategoriId = createDto.CategoryId,
            OlusturmaTr = now,
            GuncellemeTr = now
        };

        _context.Urunlers.Add(product);
        await _context.SaveChangesAsync();

        return await GetProduct(product.Id) is { Value: { } dto }
            ? CreatedAtAction(nameof(GetProduct), new { id = product.Id }, dto)
            : StatusCode(201);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto updateDto)
    {
        var product = await _context.Urunlers.FindAsync(id);
        if (product == null)
            return NotFound(new { message = $"{id} ID'li ürün bulunamadı." });

        product.Ad = updateDto.Name;
        product.StokKodu = updateDto.Sku;
        product.SatisFiyati = updateDto.SalePrice;
        product.AlisFiyati = updateDto.PurchasePrice;
        product.MinStok = updateDto.MinStockLevel;
        product.AktifMi = updateDto.IsActive;
        product.KategoriId = updateDto.CategoryId;
        product.GuncellemeTr = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Urunlers.FindAsync(id);
        if (product == null)
            return NotFound(new { message = "Ürün bulunamadı." });

        product.AktifMi = false;
        product.GuncellemeTr = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Ürün başarıyla pasife çekildi (Silinmedi)." });
    }
}