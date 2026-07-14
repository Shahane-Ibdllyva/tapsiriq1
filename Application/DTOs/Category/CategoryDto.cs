using System;

namespace Application.DTOs.Category;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime InsertDate { get; set; }
    public int Status { get; set; }
}

public class CreateCategoryDto
{
    public string Name { get; set; } = null!;
}

public class UpdateCategoryDto
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = null!;
}



public class CreateCategoryWithProductsDto
{
    public string Name { get; set; } = null!;
    public List<int>? ProductIds { get; set; } 
}