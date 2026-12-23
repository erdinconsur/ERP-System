using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ErpApi.DTOs.PurchaseOrder;
using ErpApi.Models;
using ErpApi.Data;

namespace ErpApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PurchaseOrdersController : ControllerBase
{
    private readonly ErpDbContext _context;

    public PurchaseOrdersController(ErpDbContext context)
    {
        _context = context;
    }

    private static string ToDbStatus(string? status) => (status ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "draft" or "taslak" => "Taslak",
        "ordered" or "siparisverildi" => "SiparisVerildi",
        "received" or "teslimalindi" => "TeslimAlindi",
        "cancelled" or "iptal" => "Iptal",
        _ => string.Empty
    };

    private static string ToApiStatus(string? dbStatus) => (dbStatus ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "taslak" => "Draft",
        "siparisverildi" => "Ordered",
        "teslimalindi" => "Received",
        "iptal" => "Cancelled",
        _ => dbStatus ?? string.Empty
    };

    private async Task<int> ResolveUserIdAsync()
    {
        var claimVal = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? User.FindFirstValue("id")
            ?? User.FindFirstValue("userId");

        if (int.TryParse(claimVal, out var userId) && userId > 0)
            return userId;

        var fallbackUser = await _context.Kullanicilars.OrderBy(u => u.Id).FirstOrDefaultAsync();
        return fallbackUser?.Id ?? 1;
    }

    private IQueryable<PurchaseOrderDto> ProjectOrderQuery()
    {
        return _context.SatinAlmaSiparisleris
            .Include(o => o.Tedarikci)
            .Include(o => o.SatinAlmaKalemleris)
                .ThenInclude(i => i.Urun)
            .Select(o => new PurchaseOrderDto
            {
                Id = o.Id,
                OrderNo = o.SiparisNo,
                SupplierId = o.TedarikciId,
                SupplierName = o.Tedarikci != null ? o.Tedarikci.Unvan : string.Empty,
                Status = ToApiStatus(o.Durum),
                TotalAmount = o.GenelTutar,
                CreatedBy = o.OlusturanId,
                OrderDate = o.SiparisTr,
                UpdatedAt = o.GuncellemeTr,
                Items = o.SatinAlmaKalemleris.Select(i => new PurchaseOrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.UrunId,
                    ProductName = i.Urun != null ? i.Urun.Ad : string.Empty,
                    ProductSku = i.Urun != null ? i.Urun.StokKodu : null,
                    Quantity = i.Miktar,
                    UnitPrice = i.BirimFiyat,
                    LineTotal = i.SatirTutar
                }).ToList()
            });
    }

    private Task<List<StockThresholdWarningDto>> EvaluateMaxStockWarningsAsync(
        IEnumerable<CreatePurchaseOrderItemDto> items,
        int? excludeOrderId = null)
    {
        // Urunler modelinde MaxStockLevel alanı bulunmadığı için şimdilik boş liste döndürülür.
        return Task.FromResult(new List<StockThresholdWarningDto>());
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PurchaseOrderDto>>> GetPurchaseOrders([FromQuery] string? status = null, [FromQuery] int? supplierId = null)
    {
        var query = _context.SatinAlmaSiparisleris.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            var dbStatusFilter = ToDbStatus(status);
            if (string.IsNullOrEmpty(dbStatusFilter))
                return BadRequest(new { message = "Geçersiz sipariş durumu filtresi. İzin verilenler: Draft, Ordered, Received, Cancelled." });

            query = query.Where(o => o.Durum == dbStatusFilter);
        }

        if (supplierId.HasValue)
            query = query.Where(o => o.TedarikciId == supplierId.Value);

        var orders = await query
            .Include(o => o.Tedarikci)
            .Include(o => o.SatinAlmaKalemleris)
                .ThenInclude(i => i.Urun)
            .OrderByDescending(o => o.Id)
            .Select(o => new PurchaseOrderDto
            {
                Id = o.Id,
                OrderNo = o.SiparisNo,
                SupplierId = o.TedarikciId,
                SupplierName = o.Tedarikci != null ? o.Tedarikci.Unvan : string.Empty,
                Status = ToApiStatus(o.Durum),
                TotalAmount = o.GenelTutar,
                CreatedBy = o.OlusturanId,
                OrderDate = o.SiparisTr,
                UpdatedAt = o.GuncellemeTr,
                Items = o.SatinAlmaKalemleris.Select(i => new PurchaseOrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.UrunId,
                    ProductName = i.Urun != null ? i.Urun.Ad : string.Empty,
                    ProductSku = i.Urun != null ? i.Urun.StokKodu : null,
                    Quantity = i.Miktar,
                    UnitPrice = i.BirimFiyat,
                    LineTotal = i.SatirTutar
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
        var supplierExists = await _context.Tedarikcilers.AnyAsync(s => s.Id == dto.SupplierId);
        if (!supplierExists)
            return BadRequest(new { message = $"{dto.SupplierId} ID'li tedarikçi bulunamadı." });

        var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _context.Urunlers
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

        var order = new SatinAlmaSiparisleri
        {
            SiparisNo = orderNo,
            TedarikciId = dto.SupplierId,
            Durum = "Taslak",
            OlusturanId = userId,
            SiparisTr = now,
            GuncellemeTr = now
        };

        decimal totalAmount = 0m;
        foreach (var itemDto in dto.Items)
        {
            var product = products[itemDto.ProductId];
            decimal unitPrice = itemDto.UnitPrice ?? product.AlisFiyati;
            decimal quantity = itemDto.Quantity;
            decimal lineTotal = quantity * unitPrice;
            totalAmount += lineTotal;

            order.SatinAlmaKalemleris.Add(new SatinAlmaKalemleri
            {
                UrunId = itemDto.ProductId,
                Miktar = quantity,
                BirimFiyat = unitPrice,
                SatirTutar = lineTotal
            });
        }

        order.GenelTutar = totalAmount;

        _context.SatinAlmaSiparisleris.Add(order);
        await _context.SaveChangesAsync();

        var created = await ProjectOrderQuery().FirstAsync(o => o.Id == order.Id);
        created.Warnings = warnings;

        return CreatedAtAction(nameof(GetPurchaseOrder), new { id = order.Id }, created);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<PurchaseOrderDto>> UpdateStatus(int id, UpdatePurchaseOrderStatusDto dto)
    {
        var dbTargetStatus = ToDbStatus(dto.Status);
        if (string.IsNullOrEmpty(dbTargetStatus))
            return BadRequest(new { message = "Geçersiz sipariş durumu. İzin verilenler: Draft, Ordered, Received, Cancelled." });

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = await _context.SatinAlmaSiparisleris
                .Include(o => o.SatinAlmaKalemleris)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound(new { message = $"{id} ID'li satın alma siparişi bulunamadı." });

            var previousStatus = order.Durum;
            if (string.Equals(previousStatus, dbTargetStatus, StringComparison.OrdinalIgnoreCase))
            {
                var currentOrder = await ProjectOrderQuery().FirstAsync(o => o.Id == id);
                return Ok(currentOrder);
            }

            if (string.Equals(previousStatus, "TeslimAlindi", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(dbTargetStatus, "Iptal", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Mal kabulü yapılmış (Received) sipariş doğrudan iptal edilemez; stok düzeltme/iade hareketi kullanın." });
            }

            var userId = await ResolveUserIdAsync();
            var now = DateTime.UtcNow;

            if (!string.Equals(previousStatus, "TeslimAlindi", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(dbTargetStatus, "TeslimAlindi", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var item in order.SatinAlmaKalemleris)
                {
                    _context.StokHareketleris.Add(new StokHareketleri
                    {
                        UrunId = item.UrunId,
                        DepoId = 1,
                        HareketTipi = "AlimGiris",
                        Miktar = item.Miktar,
                        ReferansTipi = "SatinAlmaSiparis",
                        ReferansId = order.Id,
                        Aciklama = $"Satın alma mal kabulü ({order.SiparisNo})",
                        OlusturanId = userId,
                        OlusturmaTr = now
                    });
                }
            }

            order.Durum = dbTargetStatus;
            order.GuncellemeTr = now;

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