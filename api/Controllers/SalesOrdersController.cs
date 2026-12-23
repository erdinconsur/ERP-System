using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ErpApi.DTOs.SalesOrder;
using ErpApi.Models;
using ErpApi.Data;

namespace ErpApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SalesOrdersController : ControllerBase
{
    private readonly ErpDbContext _context;
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Draft", "Approved", "Shipped", "Cancelled"
    };

    public SalesOrdersController(ErpDbContext context)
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

        var fallbackUser = await _context.Kullanicilars.OrderBy(u => u.Id).FirstOrDefaultAsync();
        return fallbackUser?.Id ?? 1;
    }

    private IQueryable<SalesOrderDto> ProjectOrderQuery()
    {
        return _context.SatisSiparisleris
            .Include(o => o.Musteri)
            .Include(o => o.SatisSiparisKalemleris)
                .ThenInclude(i => i.Urun)
            .Select(o => new SalesOrderDto
            {
                Id = o.Id,
                OrderNo = o.SiparisNo,
                CustomerId = o.MusteriId,
                CustomerName = o.Musteri != null ? o.Musteri.Unvan : string.Empty,
                Status = o.Durum,
                TotalAmount = o.GenelTutar,
                CreatedBy = o.OlusturanId,
                OrderDate = o.SiparisTr,
                UpdatedAt = o.GuncellemeTr,
                Items = o.SatisSiparisKalemleris.Select(i => new SalesOrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.UrunId,
                    ProductName = i.Urun != null ? i.Urun.Ad : string.Empty,
                    ProductSku = i.Urun != null ? i.Urun.StokKodu : null,
                    Quantity = (int)i.Miktar,
                    UnitPrice = i.BirimFiyat,
                    LineTotal = i.SatirTutar
                }).ToList()
            });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SalesOrderDto>>> GetSalesOrders([FromQuery] string? status = null, [FromQuery] int? customerId = null)
    {
        var query = _context.SatisSiparisleris.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(o => o.Durum == status.Trim());

        if (customerId.HasValue)
            query = query.Where(o => o.MusteriId == customerId.Value);

        var orders = await query
            .Include(o => o.Musteri)
            .Include(o => o.SatisSiparisKalemleris)
                .ThenInclude(i => i.Urun)
            .OrderByDescending(o => o.Id)
            .Select(o => new SalesOrderDto
            {
                Id = o.Id,
                OrderNo = o.SiparisNo,
                CustomerId = o.MusteriId,
                CustomerName = o.Musteri != null ? o.Musteri.Unvan : string.Empty,
                Status = o.Durum,
                TotalAmount = o.GenelTutar,
                CreatedBy = o.OlusturanId,
                OrderDate = o.SiparisTr,
                UpdatedAt = o.GuncellemeTr,
                Items = o.SatisSiparisKalemleris.Select(i => new SalesOrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.UrunId,
                    ProductName = i.Urun != null ? i.Urun.Ad : string.Empty,
                    ProductSku = i.Urun != null ? i.Urun.StokKodu : null,
                    Quantity = (int)i.Miktar,
                    UnitPrice = i.BirimFiyat,
                    LineTotal = i.SatirTutar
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
        var customerExists = await _context.Musterilers.AnyAsync(c => c.Id == dto.CustomerId);
        if (!customerExists)
            return BadRequest(new { message = $"{dto.CustomerId} ID'li müşteri bulunamadı." });

        var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _context.Urunlers
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        if (products.Count != productIds.Count)
            return BadRequest(new { message = "Sipariş kalemlerindeki ürünlerden biri veya birkaçı bulunamadı." });

        var userId = await ResolveUserIdAsync();
        var now = DateTime.UtcNow;
        var orderNo = string.IsNullOrWhiteSpace(dto.OrderNo)
            ? $"SO-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}"
            : dto.OrderNo.Trim();

        var order = new SatisSiparisleri
        {
            SiparisNo = orderNo,
            MusteriId = dto.CustomerId,
            Durum = "Draft",
            OlusturanId = userId,
            SiparisTr = now,
            GuncellemeTr = now
        };

        decimal totalAmount = 0m;
        foreach (var itemDto in dto.Items)
        {
            var product = products[itemDto.ProductId];
            var unitPrice = itemDto.UnitPrice ?? product.SatisFiyati;
            var lineTotal = itemDto.Quantity * unitPrice;
            totalAmount += lineTotal;

            order.SatisSiparisKalemleris.Add(new SatisSiparisKalemleri
            {
                UrunId = itemDto.ProductId,
                Miktar = itemDto.Quantity,
                BirimFiyat = unitPrice,
                SatirTutar = lineTotal
            });
        }

        order.GenelTutar = totalAmount;

        _context.SatisSiparisleris.Add(order);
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
            var order = await _context.SatisSiparisleris
                .Include(o => o.SatisSiparisKalemleris)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound(new { message = $"{id} ID'li satış siparişi bulunamadı." });

            var previousStatus = order.Durum;
            if (string.Equals(previousStatus, normalizedStatus, StringComparison.OrdinalIgnoreCase))
            {
                var currentOrder = await ProjectOrderQuery().FirstAsync(o => o.Id == id);
                return Ok(currentOrder);
            }

            var userId = await ResolveUserIdAsync();
            var now = DateTime.UtcNow;

            if (!string.Equals(previousStatus, "Shipped", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(normalizedStatus, "Shipped", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var item in order.SatisSiparisKalemleris)
                {
                    _context.StokHareketleris.Add(new StokHareketleri
                    {
                        UrunId = item.UrunId,
                        DepoId = 1,
                        HareketTipi = "SaleOut",
                        Miktar = item.Miktar,
                        ReferansTipi = "SalesOrder",
                        ReferansId = order.Id,
                        Aciklama = $"Satış siparişi sevkiyatı ({order.SiparisNo})",
                        OlusturanId = userId,
                        OlusturmaTr = now
                    });
                }
            }
            else if (string.Equals(previousStatus, "Shipped", StringComparison.OrdinalIgnoreCase) &&
                     string.Equals(normalizedStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var item in order.SatisSiparisKalemleris)
                {
                    _context.StokHareketleris.Add(new StokHareketleri
                    {
                        UrunId = item.UrunId,
                        DepoId = 1,
                        HareketTipi = "SaleCancel",
                        Miktar = item.Miktar,
                        ReferansTipi = "SalesOrder",
                        ReferansId = order.Id,
                        Aciklama = $"Sevk edilmiş satış siparişi iptali ({order.SiparisNo})",
                        OlusturanId = userId,
                        OlusturmaTr = now
                    });
                }
            }

            order.Durum = normalizedStatus;
            order.GuncellemeTr = now;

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