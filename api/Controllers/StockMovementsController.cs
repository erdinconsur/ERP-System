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
        private readonly ErpSystemContext _context;

        public StockMovementsController(ErpSystemContext context)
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
            var movements = await _context.StockMovements
                .Where(sm => sm.ProductId == productId)
                .ToListAsync();

            decimal totalStock = 0m;

            foreach (var sm in movements)
            {
                string type = (sm.MovementType ?? string.Empty).Trim();
                string refType = (sm.ReferenceType ?? string.Empty).Trim();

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
                    totalStock += Math.Abs(sm.Quantity);
                }
                else if (isExit)
                {
                    totalStock -= Math.Abs(sm.Quantity);
                }
                else if (type.Equals("Adjustment", StringComparison.OrdinalIgnoreCase))
                {
                    totalStock += sm.Quantity;
                }
            }

            return totalStock;
        }

        // GET: api/StockMovements
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StockMovementDto>>> GetStockMovements()
        {
            var movements = await _context.StockMovements
                .Include(sm => sm.Product)
                .OrderByDescending(sm => sm.CreatedAt)
                .ThenByDescending(sm => sm.Id)
                .Select(sm => new StockMovementDto
                {
                    Id = sm.Id,
                    ProductId = sm.ProductId,
                    ProductName = sm.Product != null ? sm.Product.Name : string.Empty,
                    Quantity = sm.Quantity,
                    MovementType = sm.MovementType,
                    Note = sm.Note,
                    CreatedAt = sm.CreatedAt
                })
                .ToListAsync();

            return Ok(movements);
        }

        // GET: api/StockMovements/stock-balance/{productId}
        [HttpGet("stock-balance/{productId}")]
        public async Task<ActionResult<object>> GetProductStockBalance(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return NotFound(new { message = "Ürün bulunamadı." });
            }

            decimal totalStock = await CalculateProductBalanceAsync(productId);

            return Ok(new
            {
                productId = product.Id,
                productName = product.Name,
                sku = product.Sku,
                currentStock = totalStock,
                minStockLevel = product.MinStockLevel,
                maxStockLevel = product.MaxStockLevel,
                isCriticalStock = product.MinStockLevel.HasValue && totalStock <= product.MinStockLevel.Value,
                isOverstock = product.MaxStockLevel.HasValue && product.MaxStockLevel.Value > 0m && totalStock > product.MaxStockLevel.Value
            });
        }

        // POST: api/StockMovements
        [HttpPost]
        public async Task<ActionResult<StockMovementDto>> CreateStockMovement([FromBody] CreateStockMovementDto createDto)
        {
            var product = await _context.Products.FindAsync(createDto.ProductId);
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

            var stockMovement = new StockMovement
            {
                ProductId = createDto.ProductId,
                Quantity = isExit ? Math.Abs(createDto.Quantity) : createDto.Quantity,
                MovementType = normalizedType,
                Note = createDto.Note,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = 1
            };

            _context.StockMovements.Add(stockMovement);
            await _context.SaveChangesAsync();

            var movementDto = new StockMovementDto
            {
                Id = stockMovement.Id,
                ProductId = stockMovement.ProductId,
                ProductName = product.Name,
                Quantity = stockMovement.Quantity,
                MovementType = stockMovement.MovementType,
                Note = stockMovement.Note,
                CreatedAt = stockMovement.CreatedAt
            };

            return CreatedAtAction(nameof(GetStockMovements), new { id = stockMovement.Id }, movementDto);
        }
    }
}