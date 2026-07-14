using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

public class ProductDetail
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string? Description { get; set; }
    public string? Color { get; set; }
    public int? StockQuantity { get; set; }

    public virtual Product Product { get; set; } = null!;
}