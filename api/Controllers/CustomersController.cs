using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ErpApi.DTOs.Common;
using ErpApi.DTOs.Customer;
using ErpApi.Models;
using ErpApi.Data;

namespace ErpApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly ErpDbContext _context;

    public CustomersController(ErpDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CustomerDto>>> GetCustomers([FromQuery] CustomerQueryParameters queryParams)
    {
        var query = _context.Musterilers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var term = queryParams.Search.Trim().ToLower();
            query = query.Where(c =>
                c.Unvan.ToLower().Contains(term) ||
                (c.Eposta != null && c.Eposta.ToLower().Contains(term)) ||
                (c.Telefon != null && c.Telefon.Contains(term)) ||
                (c.VergiNo != null && c.VergiNo.Contains(term)));
        }

        if (queryParams.IsActive.HasValue)
        {
            query = query.Where(c => (c.AktifMi ?? true) == queryParams.IsActive.Value);
        }

        var totalCount = await query.CountAsync();

        var customers = await query
            .OrderBy(c => c.Id)
            .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Unvan,
                Email = c.Eposta,
                Phone = c.Telefon,
                Address = c.Adres,
                TaxNumber = c.VergiNo,
                IsActive = c.AktifMi ?? true,
                CreatedAt = c.OlusturmaTr
            })
            .ToListAsync();

        return Ok(new PagedResult<CustomerDto>
        {
            Items = customers,
            TotalCount = totalCount,
            PageNumber = queryParams.PageNumber,
            PageSize = queryParams.PageSize
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDto>> GetCustomer(int id)
    {
        var customer = await _context.Musterilers
            .Where(c => c.Id == id)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Unvan,
                Email = c.Eposta,
                Phone = c.Telefon,
                Address = c.Adres,
                TaxNumber = c.VergiNo,
                IsActive = c.AktifMi ?? true,
                CreatedAt = c.OlusturmaTr
            })
            .FirstOrDefaultAsync();

        if (customer == null)
            return NotFound(new { message = $"{id} ID'li müşteri bulunamadı." });

        return Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> CreateCustomer(CreateCustomerDto createDto)
    {
        var customer = new Musteriler
        {
            Unvan = createDto.Name.Trim(),
            Kanal = "Genel",
            Eposta = createDto.Email?.Trim(),
            Telefon = createDto.Phone?.Trim(),
            Adres = createDto.Address?.Trim(),
            VergiNo = createDto.TaxNumber?.Trim(),
            AktifMi = createDto.IsActive,
            OlusturmaTr = DateTime.UtcNow
        };

        _context.Musterilers.Add(customer);
        await _context.SaveChangesAsync();

        var resultDto = new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Unvan,
            Email = customer.Eposta,
            Phone = customer.Telefon,
            Address = customer.Adres,
            TaxNumber = customer.VergiNo,
            IsActive = customer.AktifMi ?? true,
            CreatedAt = customer.OlusturmaTr
        };

        return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, resultDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, UpdateCustomerDto updateDto)
    {
        var customer = await _context.Musterilers.FindAsync(id);
        if (customer == null)
            return NotFound(new { message = $"{id} ID'li müşteri bulunamadı." });

        customer.Unvan = updateDto.Name.Trim();
        customer.Eposta = updateDto.Email?.Trim();
        customer.Telefon = updateDto.Phone?.Trim();
        customer.Adres = updateDto.Address?.Trim();
        customer.VergiNo = updateDto.TaxNumber?.Trim();
        customer.AktifMi = updateDto.IsActive;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var customer = await _context.Musterilers.FindAsync(id);
        if (customer == null)
            return NotFound(new { message = "Müşteri bulunamadı." });

        customer.AktifMi = false;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Müşteri başarıyla pasife çekildi (Silinmedi)." });
    }
}