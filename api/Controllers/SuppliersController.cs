using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ErpApi.DTOs.Supplier;
using ErpApi.Models;
using ErpApi.Data;

namespace ErpApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SuppliersController : ControllerBase
{
    private readonly ErpDbContext _context;

    public SuppliersController(ErpDbContext context)
    {
        _context = context;
    }

    private static SupplierDto MapToDto(Tedarikciler s) => new()
    {
        Id = s.Id,
        Name = s.Unvan,
        TaxNumber = s.VergiNo,
        Email = s.Eposta,
        Phone = s.Telefon,
        Address = s.Adres,
        IsActive = s.AktifMi ?? true,
        CreatedAt = s.OlusturmaTr
    };

    [HttpGet]
    public async Task<ActionResult<SupplierPagedResultDto>> GetSuppliers(
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 200) pageSize = 200;

        var query = _context.Tedarikcilers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(s =>
                s.Unvan.ToLower().Contains(term) ||
                (s.VergiNo != null && s.VergiNo.ToLower().Contains(term)) ||
                (s.Eposta != null && s.Eposta.ToLower().Contains(term)) ||
                (s.Telefon != null && s.Telefon.ToLower().Contains(term)));
        }

        if (isActive.HasValue)
        {
            query = query.Where(s => (s.AktifMi ?? true) == isActive.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new SupplierDto
            {
                Id = s.Id,
                Name = s.Unvan,
                TaxNumber = s.VergiNo,
                Email = s.Eposta,
                Phone = s.Telefon,
                Address = s.Adres,
                IsActive = s.AktifMi ?? true,
                CreatedAt = s.OlusturmaTr
            })
            .ToListAsync();

        return Ok(new SupplierPagedResultDto
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SupplierDto>> GetSupplier(int id)
    {
        var supplier = await _context.Tedarikcilers.FindAsync(id);
        if (supplier == null)
            return NotFound(new { message = $"{id} ID'li tedarikçi bulunamadı." });

        return Ok(MapToDto(supplier));
    }

    [HttpPost]
    public async Task<ActionResult<SupplierDto>> CreateSupplier(CreateSupplierDto dto)
    {
        var supplier = new Tedarikciler
        {
            Unvan = dto.Name.Trim(),
            VergiNo = string.IsNullOrWhiteSpace(dto.TaxNumber) ? null : dto.TaxNumber.Trim(),
            Eposta = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),
            Telefon = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim(),
            Adres = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim(),
            AktifMi = dto.IsActive,
            OlusturmaTr = DateTime.UtcNow
        };

        _context.Tedarikcilers.Add(supplier);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSupplier), new { id = supplier.Id }, MapToDto(supplier));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SupplierDto>> UpdateSupplier(int id, UpdateSupplierDto dto)
    {
        var supplier = await _context.Tedarikcilers.FindAsync(id);
        if (supplier == null)
            return NotFound(new { message = $"{id} ID'li tedarikçi bulunamadı." });

        supplier.Unvan = dto.Name.Trim();
        supplier.VergiNo = string.IsNullOrWhiteSpace(dto.TaxNumber) ? null : dto.TaxNumber.Trim();
        supplier.Eposta = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        supplier.Telefon = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();
        supplier.Adres = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim();
        supplier.AktifMi = dto.IsActive;

        await _context.SaveChangesAsync();

        return Ok(MapToDto(supplier));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeactivateSupplier(int id)
    {
        var supplier = await _context.Tedarikcilers.FindAsync(id);
        if (supplier == null)
            return NotFound(new { message = $"{id} ID'li tedarikçi bulunamadı." });

        supplier.AktifMi = false;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}