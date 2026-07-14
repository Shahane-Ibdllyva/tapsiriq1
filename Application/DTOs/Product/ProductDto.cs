using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class ProductCreateDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public string? Color { get; set; }
    public int StockQuantity { get; set; }
    public List<int> CategoryIds { get; set; } = new List<int>();
}
public class UpdateProductDto
{
    
    public int Id { get; set; }


    public string? Name { get; set; } = null;


    public decimal? Price { get; set; } = null;

    
    public List<int> CategoryIds { get; set; } = new List<int>();
}

public class UpdateProductWithCategoryDto
{
    [Required(ErrorMessage = "Məhsulun ID-si mütləq göndərilməlidir.")]
    public int Id { get; set; }

    public List<int> CategoryIds { get; set; } = new List<int>();
}