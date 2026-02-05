using InventoryApi.Dtos;

namespace InventoryApi.Services;

public static class ProductValidator
{
    public static List<string> Validate(CreateProductDto dto, DateOnly today)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(dto.Name))
            errors.Add("Name is required.");

        // CR-005: si es perecible -> Lote y FechaCaducidad obligatorios
        if (dto.IsPerishable)
        {
            if (string.IsNullOrWhiteSpace(dto.Lot))
                errors.Add("Lot is required for perishable products.");

            if (dto.ExpirationDate == null)
                errors.Add("ExpirationDate is required for perishable products.");
            else if (dto.ExpirationDate < today)
                errors.Add("ExpirationDate must be today or later.");
        }

        return errors;
    }
}
