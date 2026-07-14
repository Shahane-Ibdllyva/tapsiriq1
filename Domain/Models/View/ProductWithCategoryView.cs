using System;

namespace Domain.Entities;



public class ProductWithCategoryView
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal Price { get; set; }
    public string? CategoryIds { get; set; }
    public string? CategoryNames { get; set; }
}