using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ErpApi.DTOs.SalesOrder;
using ErpApi.Models;

namespace ErpApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SalesOrdersController : ControllerBase
{
    private readonly ErpSystemContext _context;
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Draft", "Approved", "Shipped", "Cancelled"
    };

    public SalesOrdersController(ErpSystemContext context)
    {
        _context = context;
    }

    private async Task<int> ResolveUserIdAsync()
    {
        var claimVal = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? User.FindFirstValue("id")
            ?? User.FindFirstValue("userId");

        if (int.TryParse(claimVal, out var userId) && userId > 0)
            return userId;

        var fallbackUser = await _context.Users.OrderBy(u => u.Id).FirstOrDefaultAsync();
        return fallbackUser?.Id ?? 1;
    }

    private IQueryable<SalesOrderDto> ProjectOrderQuery()
    {
        return _context.SalesOrders
            .Include(o => o.Customer)
            .Include(o => o.SalesOrderItems)
                .ThenInclude(i => i.Product)
            .Select(o => new SalesOrderDto
            {
                Id = o.Id,
                OrderNo = o.OrderNo,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer != null ? o.Customer.Name : string.Empty,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                CreatedBy = o.CreatedBy,
                OrderDate = o.OrderDate,
                UpdatedAt = o.UpdatedAt,
                Items = o.SalesOrderItems.Select(i => new SalesOrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product != null ? i.Product.Name : string.Empty,
                    ProductSku = i.Product != null ? i.Product.Sku : null,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.LineTotal
                }).ToList()
            });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SalesOrderDto>>> GetSalesOrders([FromQuery] string? status = null, [FromQuery] int? customerId = null)
    {
        var query = _context.SalesOrders.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(o => o.Status == status.Trim());

        if (customerId.HasValue)
            query = query.Where(o => o.CustomerId == customerId.Value);

        var orders = await query
            .Include(o => o.Customer)
            .Include(o => o.SalesOrderItems)
                .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.Id)
            .Select(o => new SalesOrderDto
            {
                Id = o.Id,
                OrderNo = o.OrderNo,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer != null ? o.Customer.Name : string.Empty,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                CreatedBy = o.CreatedBy,
                OrderDate = o.OrderDate,
                UpdatedAt = o.UpdatedAt,
                Items = o.SalesOrderItems.Select(i => new SalesOrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product != null ? i.Product.Name : string.Empty,
                    ProductSku = i.Product != null ? i.Product.Sku : null,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.LineTotal
                }).ToList()
            })
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SalesOrderDto>> GetSalesOrder(int id)
    {
        var order = await ProjectOrderQuery().FirstOrDefaultAsync(o => o.Id == id);
        if (order == null)
            return NotFound(new { message = $"{id} ID'li satış siparişi bulunamadı." });

        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<SalesOrderDto>> CreateSalesOrder(CreateSalesOrderDto dto)
    {
        var customerExists = await _context.Customers.AnyAsync(c => c.Id == dto.CustomerId);
        if (!customerExists)
            return BadRequest(new { message = $"{dto.CustomerId} ID'li müşteri bulunamadı." });

        var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        if (products.Count != productIds.Count)
            return BadRequest(new { message = "Sipariş kalemlerindeki ürünlerden biri veya birkaçı bulunamadı." });

        var userId = await ResolveUserIdAsync();
        var now = DateTime.UtcNow;
        var orderNo = string.IsNullOrWhiteSpace(dto.OrderNo)
            ? $"SO-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}"
            : dto.OrderNo.Trim();

        var order = new SalesOrder
        {
            OrderNo = orderNo,
            CustomerId = dto.CustomerId,
            Status = "Draft",
            CreatedBy = userId,
            OrderDate = now,
            UpdatedAt = now
        };

        decimal totalAmount = 0m;
        foreach (var itemDto in dto.Items)
        {
            var product = products[itemDto.ProductId];
            var unitPrice = itemDto.UnitPrice ?? product.SalePrice;
            var lineTotal = itemDto.Quantity * unitPrice;
            totalAmount += lineTotal;

            order.SalesOrderItems.Add(new SalesOrderItem
            {
                ProductId = itemDto.ProductId,
                Quantity = itemDto.Quantity,
                UnitPrice = unitPrice,
                LineTotal = lineTotal
            });
        }

        order.TotalAmount = totalAmount;

        _context.SalesOrders.Add(order);
        await _context.SaveChangesAsync();

        var created = await ProjectOrderQuery().FirstAsync(o => o.Id == order.Id);
        return CreatedAtAction(nameof(GetSalesOrder), new { id = order.Id }, created);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<SalesOrderDto>> UpdateStatus(int id, UpdateSalesOrderStatusDto dto)
    {
        if (!AllowedStatuses.Contains(dto.Status.Trim()))
            return BadRequest(new { message = "Geçersiz sipariş durumu. İzin verilenler: Draft, Approved, Shipped, Cancelled." });

        var normalizedStatus = AllowedStatuses.First(s => s.Equals(dto.Status.Trim(), StringComparison.OrdinalIgnoreCase));

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = await _context.SalesOrders
                .Include(o => o.SalesOrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound(new { message = $"{id} ID'li satış siparişi bulunamadı." });

            var previousStatus = order.Status;
            if (string.Equals(previousStatus, normalizedStatus, StringComparison.OrdinalIgnoreCase))
            {
                var currentOrder = await ProjectOrderQuery().FirstAsync(o => o.Id == id);
                return Ok(currentOrder);
            }

            var userId = await ResolveUserIdAsync();
            var now = DateTime.UtcNow;

            // İlk kez Shipped durumuna geçiyorsa her kalem için SaleOut hareketi aç
            if (!string.Equals(previousStatus, "Shipped", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(normalizedStatus, "Shipped", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var item in order.SalesOrderItems)
                {
                    _context.StockMovements.Add(new StockMovement
                    {
                        ProductId = item.ProductId,
                        MovementType = "SaleOut",
                        Quantity = item.Quantity,
                        ReferenceType = "SalesOrder",
                        ReferenceId = order.Id,
                        Note = $"Satış siparişi sevkiyatı ({order.OrderNo})",
                        CreatedBy = userId,
                        CreatedAt = now
                    });
                }
            }
            // Daha önce Shipped olmuş bir sipariş Cancelled yapılıyorsa SaleCancel ile stoğa geri al
            else if (string.Equals(previousStatus, "Shipped", StringComparison.OrdinalIgnoreCase) &&
                     string.Equals(normalizedStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var item in order.SalesOrderItems)
                {
                    _context.StockMovements.Add(new StockMovement
                    {
                        ProductId = item.ProductId,
                        MovementType = "SaleCancel",
                        Quantity = item.Quantity,
                        ReferenceType = "SalesOrder",
                        ReferenceId = order.Id,
                        Note = $"Sevk edilmiş satış siparişi iptali ({order.OrderNo})",
                        CreatedBy = userId,
                        CreatedAt = now
                    });
                }
            }

            order.Status = normalizedStatus;
            order.UpdatedAt = now;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var updated = await ProjectOrderQuery().FirstAsync(o => o.Id == id);
            return Ok(updated);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { message = "Sipariş durumu güncellenirken hata oluştu.", detail = ex.Message });
        }
    }
}