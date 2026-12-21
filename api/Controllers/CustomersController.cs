using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ErpApi.DTOs.Common;
using ErpApi.DTOs.Customer;
using ErpApi.Models;

namespace ErpApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly ErpSystemContext _context;

    public CustomersController(ErpSystemContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CustomerDto>>> GetCustomers([FromQuery] CustomerQueryParameters queryParams)
    {
        var query = _context.Customers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var term = queryParams.Search.Trim().ToLower();
            query = query.Where(c =>
                (c.Name != null && c.Name.ToLower().Contains(term)) ||
                (c.Email != null && c.Email.ToLower().Contains(term)) ||
                (c.Phone != null && c.Phone.Contains(term)) ||
                (c.TaxNumber != null && c.TaxNumber.Contains(term)));
        }

        if (queryParams.IsActive.HasValue)
        {
            query = query.Where(c => c.IsActive == queryParams.IsActive.Value);
        }

        var totalCount = await query.CountAsync();

        var customers = await query
            .OrderBy(c => c.Id)
            .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name ?? string.Empty,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address,
                TaxNumber = c.TaxNumber,
                IsActive = c.IsActive ?? true,
                CreatedAt = c.CreatedAt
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
        var customer = await _context.Customers
            .Where(c => c.Id == id)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name ?? string.Empty,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address,
                TaxNumber = c.TaxNumber,
                IsActive = c.IsActive ?? true,
                CreatedAt = c.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (customer == null)
            return NotFound(new { message = $"{id} ID'li müşteri bulunamadı." });

        return Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> CreateCustomer(CreateCustomerDto createDto)
    {
        var customer = new Customer
        {
            Name = createDto.Name.Trim(),
            Email = createDto.Email?.Trim(),
            Phone = createDto.Phone?.Trim(),
            Address = createDto.Address?.Trim(),
            TaxNumber = createDto.TaxNumber?.Trim(),
            IsActive = createDto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        var resultDto = new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Address = customer.Address,
            TaxNumber = customer.TaxNumber,
            IsActive = customer.IsActive ?? true,
            CreatedAt = customer.CreatedAt
        };

        return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, resultDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, UpdateCustomerDto updateDto)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
            return NotFound(new { message = $"{id} ID'li müşteri bulunamadı." });

        customer.Name = updateDto.Name.Trim();
        customer.Email = updateDto.Email?.Trim();
        customer.Phone = updateDto.Phone?.Trim();
        customer.Address = updateDto.Address?.Trim();
        customer.TaxNumber = updateDto.TaxNumber?.Trim();
        customer.IsActive = updateDto.IsActive;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
            return NotFound(new { message = "Müşteri bulunamadı." });

        customer.IsActive = false;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Müşteri başarıyla pasife çekildi (Silinmedi)." });
    }
}