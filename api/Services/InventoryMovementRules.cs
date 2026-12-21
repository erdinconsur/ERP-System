using ErpApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class InventorySummaryController : ControllerBase
{
    private readonly ErpSystemContext _context;

    public InventorySummaryController(ErpSystemContext context)
    {
        _context = context;
    }

    [HttpGet("alerts")]
    public async Task<IActionResult> GetAlerts()
    {
        var products = await _context.Products.ToListAsync();
        var movements = await _context.StockMovements
            .Select(m => new { m.ProductId, m.MovementType, m.Quantity })
            .ToListAsync();

        var stockMap = movements
            .GroupBy(m => m.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(m => m.MovementType switch
                {
                    "PurchaseReceipt" or "Return" or "SaleCancel" => m.Quantity,
                    "SaleOut" => -m.Quantity,
                    "Adjustment" => m.Quantity,
                    _ => 0m
                }));

        var criticalItems = new List<object>();
        var overstockItems = new List<object>();

        foreach (var p in products)
        {
            var current = stockMap.GetValueOrDefault(p.Id, 0m);
            if (p.MinStockLevel.HasValue && current <= p.MinStockLevel.Value)
            {
                criticalItems.Add(new { p.Id, p.Name, p.Sku, currentStock = current, minStockLevel = p.MinStockLevel });
            }
            if (p.MaxStockLevel.HasValue && p.MaxStockLevel.Value > 0m && current > p.MaxStockLevel.Value)
            {
                overstockItems.Add(new { p.Id, p.Name, p.Sku, currentStock = current, maxStockLevel = p.MaxStockLevel });
            }
        }

        var openPurchaseAmount = await _context.PurchaseOrders
            .Where(o => o.Status == "Draft" || o.Status == "Ordered")
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

        return Ok(new
        {
            criticalCount = criticalItems.Count,
            overstockCount = overstockItems.Count,
            openPurchaseAmount,
            criticalItems,
            overstockItems
        });
    }
}