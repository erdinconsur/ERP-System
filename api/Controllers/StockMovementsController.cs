using ErpApi.Data;
using ErpApi.DTOs.StockMovement;
using ErpApi.Models;
using ErpApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockMovementsController : ControllerBase
    {
        private readonly ErpDbContext _context;

        public StockMovementsController(ErpDbContext context)
        {
            _context = context;
        }

        private static string? NormalizeMovementType(string? rawType)
        {
            if (string.IsNullOrWhiteSpace(rawType))
                return null;

            return rawType.Trim().ToLowerInvariant() switch
            {
                "in" or "purchasereceipt" => "PurchaseReceipt",
                "out" or "saleout" => "SaleOut",
                "salecancel" => "SaleCancel",
                "adjustment" => "Adjustment",
                "return" => "Return",
                _ => null
            };
        }

        private async Task<decimal> CalculateProductBalanceAsync(int productId)
        {
            var movements = await _context.StokHareketleris
                .Where(sm => sm.UrunId == productId)
                .ToListAsync();

            decimal totalStock = 0m;

            foreach (var sm in movements)
            {
                string type = (sm.HareketTipi ?? string.Empty).Trim();
                string refType = (sm.ReferansTipi ?? string.Empty).Trim();

                bool isEntry = type.Equals("PurchaseReceipt", StringComparison.OrdinalIgnoreCase) ||
                               type.Equals("Return", StringComparison.OrdinalIgnoreCase) ||
                               type.Equals("SaleCancel", StringComparison.OrdinalIgnoreCase) ||
                               type.Equals("In", StringComparison.OrdinalIgnoreCase) ||
                               refType.Equals("PurchaseOrder", StringComparison.OrdinalIgnoreCase);

                bool isExit = type.Equals("SaleOut", StringComparison.OrdinalIgnoreCase) ||
                              type.Equals("Out", StringComparison.OrdinalIgnoreCase) ||
                              refType.Equals("SalesOrder", StringComparison.OrdinalIgnoreCase);

                if (isEntry)
                {
                    totalStock += Math.Abs(sm.Miktar);
                }
                else if (isExit)
                {
                    totalStock -= Math.Abs(sm.Miktar);
                }
                else if (type.Equals("Adjustment", StringComparison.OrdinalIgnoreCase))
                {
                    totalStock += sm.Miktar;
                }
            }

            return totalStock;
        }

        // GET: api/StockMovements
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StockMovementDto>>> GetStockMovements()
        {
            var movements = await _context.StokHareketleris
                .Include(sm => sm.Urun)
                .OrderByDescending(sm => sm.OlusturmaTr)
                .ThenByDescending(sm => sm.Id)
                .Select(sm => new StockMovementDto
                {
                    Id = (int)sm.Id,
                    ProductId = sm.UrunId,
                    ProductName = sm.Urun != null ? sm.Urun.Ad : string.Empty,
                    Quantity = sm.Miktar,
                    MovementType = sm.HareketTipi,
                    Note = sm.Aciklama,
                    CreatedAt = sm.OlusturmaTr
                })
                .ToListAsync();

            return Ok(movements);
        }

        // GET: api/StockMovements/stock-balance/{productId}
        [HttpGet("stock-balance/{productId}")]
        public async Task<ActionResult<object>> GetProductStockBalance(int productId)
        {
            var product = await _context.Urunlers.FindAsync(productId);
            if (product == null)
            {
                return NotFound(new { message = "Ürün bulunamadı." });
            }

            decimal totalStock = await CalculateProductBalanceAsync(productId);

            return Ok(new
            {
                productId = product.Id,
                productName = product.Ad,
                sku = product.StokKodu,
                currentStock = totalStock,
                minStockLevel = product.MinStok,
                maxStockLevel = (decimal?)null,
                isCriticalStock = totalStock <= product.MinStok,
                isOverstock = false
            });
        }

        // POST: api/StockMovements
        [HttpPost]
        public async Task<ActionResult<StockMovementDto>> CreateStockMovement([FromBody] CreateStockMovementDto createDto)
        {
            var product = await _context.Urunlers.FindAsync(createDto.ProductId);
            if (product == null)
            {
                return BadRequest(new { message = "Belirtilen ID'ye sahip ürün bulunamadı." });
            }

            var normalizedType = NormalizeMovementType(createDto.MovementType);
            if (normalizedType == null)
            {
                return BadRequest(new
                {
                    message = "Geçersiz hareket tipi. Kullanılabilir değerler: PurchaseReceipt, SaleOut, SaleCancel, Adjustment, Return (veya IN / OUT)."
                });
            }

            var (isValid, errorMessage) = InventoryMovementRules.ValidateMovement(
                normalizedType,
                createDto.Quantity,
                createDto.Note);

            if (!isValid)
            {
                return BadRequest(new { message = errorMessage });
            }

            bool isExit = normalizedType == "SaleOut";
            decimal delta = isExit ? -Math.Abs(createDto.Quantity) : createDto.Quantity;

            if (delta < 0)
            {
                decimal currentStock = await CalculateProductBalanceAsync(createDto.ProductId);
                if (currentStock + delta < 0)
                {
                    return BadRequest(new
                    {
                        message = $"Yetersiz stok! Mevcut stok: {currentStock}, istenen çıkış: {Math.Abs(delta)}."
                    });
                }
            }

            var stockMovement = new StokHareketleri
            {
                UrunId = createDto.ProductId,
                DepoId = 1,
                Miktar = isExit ? Math.Abs(createDto.Quantity) : createDto.Quantity,
                HareketTipi = normalizedType,
                Aciklama = createDto.Note,
                OlusturmaTr = DateTime.UtcNow,
                OlusturanId = 1
            };

            _context.StokHareketleris.Add(stockMovement);
            await _context.SaveChangesAsync();

            var movementDto = new StockMovementDto
            {
                Id = (int)stockMovement.Id,
                ProductId = stockMovement.UrunId,
                ProductName = product.Ad,
                Quantity = stockMovement.Miktar,
                MovementType = stockMovement.HareketTipi,
                Note = stockMovement.Aciklama,
                CreatedAt = stockMovement.OlusturmaTr
            };

            return CreatedAtAction(nameof(GetStockMovements), new { id = stockMovement.Id }, movementDto);
        }
    }
}