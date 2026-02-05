using System.Text;
using InventoryApi.Dtos;
using InventoryApi.Models;
using InventoryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ProductStore _store;

    public ProductsController(ProductStore store)
    {
        _store = store;
    }

    // GET: /api/products
    [HttpGet]
    public IActionResult GetAll()
    {
        var data = _store.GetAll();
        return Ok(new
        {
            success = true,
            message = "Products listed successfully",
            total = data.Count,
            data
        });
    }

    // POST: /api/products
    [HttpPost]
    public IActionResult Create([FromBody] CreateProductDto dto)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var errors = ProductValidator.Validate(dto, today);

        if (errors.Any())
        {
            return BadRequest(new
            {
                success = false,
                message = "Validation errors",
                errors
            });
        }

        var product = new Product
        {
            Name = dto.Name,
            IsPerishable = dto.IsPerishable,
            Lot = dto.Lot,
            ExpirationDate = dto.ExpirationDate
        };

        _store.Add(product);

        return Created($"/api/products/{product.Id}", new
        {
            success = true,
            message = "Product created successfully",
            data = product
        });
    }

    // Reporte (condición de Opción A)
    // GET: /api/products/report
    [HttpGet("report")]
    public IActionResult Report()
    {
        var items = _store.GetAll().Select(p => new
        {
            p.Id,
            p.Name,
            p.IsPerishable,
            p.Lot,
            p.ExpirationDate,
            p.CreatedAtUtc
        });

        return Ok(new
        {
            success = true,
            message = "Inventory report generated",
            generatedAtUtc = DateTime.UtcNow,
            total = items.Count(),
            data = items
        });
    }

    // Exportación CSV (condición de Opción A)
    // GET: /api/products/export
    [HttpGet("export")]
    public IActionResult ExportCsv()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,Name,IsPerishable,Lot,ExpirationDate,CreatedAtUtc");

        foreach (var p in _store.GetAll())
        {
            sb.AppendLine($"{p.Id},{Escape(p.Name)},{p.IsPerishable},{Escape(p.Lot)},{p.ExpirationDate},{p.CreatedAtUtc:o}");
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", "inventory_export.csv");
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "";

        // Si observe: CSV necesita comillas dobles escapadas como ""
        var escaped = value.Replace("\"", "\"\"");

        // Si tiene coma, salto de línea o comillas, se encierra entre comillas
        if (escaped.Contains(',') || escaped.Contains('\n') || escaped.Contains('\r') || escaped.Contains('"'))
            return $"\"{escaped}\"";

        return escaped;
    }
}
