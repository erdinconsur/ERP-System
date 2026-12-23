using ErpApi.Data;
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
    private readonly ErpDbContext _context;

    public InventorySummaryController(ErpDbContext context)
    {
        _context = context;
    }

    [HttpGet("alerts")]
    public async Task<IActionResult> GetAlerts()
    {
        var products = await _context.Urunlers.ToListAsync();
        var movements = await _context.StokHareketleris
            .Select(m => new { m.UrunId, m.HareketTipi, m.Miktar })
            .ToListAsync();

        var stockMap = movements
            .GroupBy(m => m.UrunId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(m => m.HareketTipi switch
                {
                    "PurchaseReceipt" or "Return" or "SaleCancel" => m.Miktar,
                    "SaleOut" => -m.Miktar,
                    "Adjustment" => m.Miktar,
                    _ => 0m
                }));

        var criticalItems = new List<object>();
        var overstockItems = new List<object>();

        foreach (var p in products)
        {
            var current = stockMap.GetValueOrDefault(p.Id, 0m);
            if (current <= p.MinStok)
            {
                criticalItems.Add(new { p.Id, Name = p.Ad, Sku = p.StokKodu, currentStock = current, minStockLevel = p.MinStok });
            }
        }

        var openPurchaseAmount = await _context.SatinAlmaSiparisleris
            .Where(o => o.Durum == "Draft" || o.Durum == "Ordered")
            .SumAsync(o => (decimal?)o.GenelTutar) ?? 0m;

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