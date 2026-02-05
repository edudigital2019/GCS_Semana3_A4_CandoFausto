namespace InventoryApi.Models;

public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;

    // Marca si el producto es perecible
    public bool IsPerishable { get; set; }

    // CR-005: obligatorios solo si IsPerishable = true
    public string? Lot { get; set; }
    public DateOnly? ExpirationDate { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
