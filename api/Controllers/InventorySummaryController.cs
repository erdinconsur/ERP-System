namespace ErpApi.Services;

public static class InventoryMovementRules
{
    public static readonly HashSet<string> AllowedMovementTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "PurchaseReceipt",
        "SaleOut",
        "SaleCancel",
        "Return",
        "Adjustment"
    };

    public static (bool IsValid, string? ErrorMessage) ValidateMovement(string movementType, decimal quantity, string? note)
    {
        if (!AllowedMovementTypes.Contains(movementType))
            return (false, "Geçersiz stok hareket tipi.");

        if (string.Equals(movementType, "Adjustment", StringComparison.OrdinalIgnoreCase))
        {
            if (quantity == 0m)
                return (false, "Sayım düzeltmesinde (Adjustment) miktar 0 olamaz.");
            if (string.IsNullOrWhiteSpace(note))
                return (false, "Sayım düzeltmesi için gerekçe/not zorunludur.");
            return (true, null);
        }

        if (quantity <= 0m)
            return (false, $"{movementType} hareketinde miktar 0'dan büyük olmalıdır.");

        if ((string.Equals(movementType, "Return", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(movementType, "SaleCancel", StringComparison.OrdinalIgnoreCase)) &&
            string.IsNullOrWhiteSpace(note))
        {
            return (false, "İade veya satış iptali hareketinde referans/not zorunludur.");
        }

        return (true, null);
    }
}