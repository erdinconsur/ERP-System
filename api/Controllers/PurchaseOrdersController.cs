using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ErpApi.DTOs.PurchaseOrder;
using ErpApi.Models;

namespace ErpApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PurchaseOrdersController : ControllerBase
{
    private readonly ErpSystemContext _context;
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Draft", "Ordered", "Received", "Cancelled"
    };

    public PurchaseOrdersController(ErpSystemContext context)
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

    private IQueryable<PurchaseOrderDto> ProjectOrderQuery()
    {
        return _context.PurchaseOrders
            .Include(o => o.Supplier)
            .Include(o => o.PurchaseOrderItems)
                .ThenInclude(i => i.Product)
            .Select(o => new PurchaseOrderDto
            {
                Id = o.Id,
                OrderNo = o.OrderNo,
                SupplierId = o.SupplierId,
                SupplierName = o.Supplier != null ? o.Supplier.Name : string.Empty,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                CreatedBy = o.CreatedBy,
                OrderDate = o.OrderDate,
                UpdatedAt = o.UpdatedAt,
                Items = o.PurchaseOrderItems.Select(i => new PurchaseOrderItemDto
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

    private async Task<List<StockThresholdWarningDto>> EvaluateMaxStockWarningsAsync(
        IEnumerable<CreatePurchaseOrderItemDto> items,
        int? excludeOrderId = null)
    {
        var groupedItems = items
            .GroupBy(i => i.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        if (groupedItems.Count == 0)
            return new List<StockThresholdWarningDto>();

        var productIds = groupedItems.Keys.ToList();

        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        var movements = await _context.StockMovements
            .Where(m => productIds.Contains(m.ProductId))
            .Select(m => new { m.ProductId, m.MovementType, m.Quantity })
            .ToListAsync();

        var currentStocks = new Dictionary<int, decimal>();
        foreach (var productId in productIds)
        {
            decimal balance = 0m;
            foreach (var m in movements.Where(x => x.ProductId == productId))
            {
                balance += m.MovementType switch
                {
                    "PurchaseReceipt" => m.Quantity,
                    "Return" => m.Quantity,
                    "SaleCancel" => m.Quantity,
                    "SaleOut" => -m.Quantity,
                    "Adjustment" => m.Quantity,
                    _ => 0m
                };
            }
            currentStocks[productId] = balance;
        }

        var openOrderedQuery = _context.PurchaseOrderItems
            .Include(poi => poi.PurchaseOrder)
            .Where(poi =>
                productIds.Contains(poi.ProductId) &&
                poi.PurchaseOrder != null &&
                poi.PurchaseOrder.Status == "Ordered");

        if (excludeOrderId.HasValue)
            openOrderedQuery = openOrderedQuery.Where(poi => poi.PurchaseOrderId != excludeOrderId.Value);

        var openOrderedSums = await openOrderedQuery
            .GroupBy(poi => poi.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToDictionaryAsync(x => x.ProductId, x => x.Quantity);

        var warnings = new List<StockThresholdWarningDto>();

        foreach (var (productId, requestedQty) in groupedItems)
        {
            if (!products.TryGetValue(productId, out var product))
                continue;

            var maxStock = product.MaxStockLevel;
            if (!maxStock.HasValue || maxStock.Value <= 0m)
                continue;

            var currentStock = currentStocks.GetValueOrDefault(productId, 0m);
            var openOrdered = openOrderedSums.GetValueOrDefault(productId, 0m);
            var projectedStock = currentStock + openOrdered + requestedQty;

            if (projectedStock > maxStock.Value)
            {
                warnings.Add(new StockThresholdWarningDto
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    CurrentStock = currentStock,
                    OpenOrderedQuantity = openOrdered,
                    RequestedQuantity = requestedQty,
                    ProjectedStock = projectedStock,
                    MaxStockLevel = maxStock.Value,
                    Message = $"{product.Name} için tahmini stok ({projectedStock:0.##}), maksimum stok sınırını ({maxStock.Value:0.##}) aşıyor. Likidite/depo riski oluşabilir."
                });
            }
        }

        return warnings;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PurchaseOrderDto>>> GetPurchaseOrders([FromQuery] string? status = null, [FromQuery] int? supplierId = null)
    {
        var query = _context.PurchaseOrders.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(o => o.Status == status.Trim());

        if (supplierId.HasValue)
            query = query.Where(o => o.SupplierId == supplierId.Value);

        var orders = await query
            .Include(o => o.Supplier)
            .Include(o => o.PurchaseOrderItems)
                .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.Id)
            .Select(o => new PurchaseOrderDto
            {
                Id = o.Id,
                OrderNo = o.OrderNo,
                SupplierId = o.SupplierId,
                SupplierName = o.Supplier != null ? o.Supplier.Name : string.Empty,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                CreatedBy = o.CreatedBy,
                OrderDate = o.OrderDate,
                UpdatedAt = o.UpdatedAt,
                Items = o.PurchaseOrderItems.Select(i => new PurchaseOrderItemDto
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
    public async Task<ActionResult<PurchaseOrderDto>> GetPurchaseOrder(int id)
    {
        var order = await ProjectOrderQuery().FirstOrDefaultAsync(o => o.Id == id);
        if (order == null)
            return NotFound(new { message = $"{id} ID'li satın alma siparişi bulunamadı." });

        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<PurchaseOrderDto>> CreatePurchaseOrder(CreatePurchaseOrderDto dto)
    {
        var supplierExists = await _context.Suppliers.AnyAsync(s => s.Id == dto.SupplierId);
        if (!supplierExists)
            return BadRequest(new { message = $"{dto.SupplierId} ID'li tedarikçi bulunamadı." });

        var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        if (products.Count != productIds.Count)
            return BadRequest(new { message = "Sipariş kalemlerindeki ürünlerden biri veya birkaçı bulunamadı." });

        var warnings = await EvaluateMaxStockWarningsAsync(dto.Items);

        var userId = await ResolveUserIdAsync();
        var now = DateTime.UtcNow;
        var orderNo = string.IsNullOrWhiteSpace(dto.OrderNo)
            ? $"PO-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}"
            : dto.OrderNo.Trim();

        var order = new PurchaseOrder
        {
            OrderNo = orderNo,
            SupplierId = dto.SupplierId,
            Status = "Draft",
            CreatedBy = userId,
            OrderDate = now,
            UpdatedAt = now
        };

        decimal totalAmount = 0m;
        foreach (var itemDto in dto.Items)
        {
            var product = products[itemDto.ProductId];
            decimal fallbackPrice = product.PurchasePrice ?? 0m;
            decimal unitPrice = itemDto.UnitPrice ?? fallbackPrice;
            decimal quantity = itemDto.Quantity;
            decimal lineTotal = quantity * unitPrice;
            totalAmount += lineTotal;

            order.PurchaseOrderItems.Add(new PurchaseOrderItem
            {
                ProductId = itemDto.ProductId,
                Quantity = quantity,
                UnitPrice = unitPrice,
                LineTotal = lineTotal
            });
        }

        order.TotalAmount = totalAmount;

        _context.PurchaseOrders.Add(order);
        await _context.SaveChangesAsync();

        var created = await ProjectOrderQuery().FirstAsync(o => o.Id == order.Id);
        created.Warnings = warnings;

        return CreatedAtAction(nameof(GetPurchaseOrder), new { id = order.Id }, created);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<PurchaseOrderDto>> UpdateStatus(int id, UpdatePurchaseOrderStatusDto dto)
    {
        if (!AllowedStatuses.Contains(dto.Status.Trim()))
            return BadRequest(new { message = "Geçersiz sipariş durumu. İzin verilenler: Draft, Ordered, Received, Cancelled." });

        var normalizedStatus = AllowedStatuses.First(s => s.Equals(dto.Status.Trim(), StringComparison.OrdinalIgnoreCase));

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = await _context.PurchaseOrders
                .Include(o => o.PurchaseOrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound(new { message = $"{id} ID'li satın alma siparişi bulunamadı." });

            var previousStatus = order.Status;
            if (string.Equals(previousStatus, normalizedStatus, StringComparison.OrdinalIgnoreCase))
            {
                var currentOrder = await ProjectOrderQuery().FirstAsync(o => o.Id == id);
                return Ok(currentOrder);
            }

            if (string.Equals(previousStatus, "Received", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(normalizedStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Mal kabulü yapılmış (Received) sipariş doğrudan iptal edilemez; stok düzeltme/iade hareketi kullanın." });
            }

            var userId = await ResolveUserIdAsync();
            var now = DateTime.UtcNow;

            if (!string.Equals(previousStatus, "Received", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(normalizedStatus, "Received", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var item in order.PurchaseOrderItems)
                {
                    _context.StockMovements.Add(new StockMovement
                    {
                        ProductId = item.ProductId,
                        MovementType = "PurchaseReceipt",
                        Quantity = item.Quantity,
                        ReferenceType = "PurchaseOrder",
                        ReferenceId = order.Id,
                        Note = $"Satın alma mal kabulü ({order.OrderNo})",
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
            return StatusCode(500, new { message = "Satın alma siparişi güncellenirken hata oluştu.", detail = ex.Message });
        }
    }
}