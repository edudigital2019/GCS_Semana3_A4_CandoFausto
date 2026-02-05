namespace InventoryApi.Dtos;

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public bool IsPerishable { get; set; }

    // CR-005
    public string? Lot { get; set; }
    public DateOnly? ExpirationDate { get; set; }
}
