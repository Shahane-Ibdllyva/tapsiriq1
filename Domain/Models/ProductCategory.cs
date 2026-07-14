using System;
using Domain.Models;

namespace Domain.Entities;

public class ProductCategory
{
    public int Id { get; set; } 

    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;

    public int CategoryId { get; set; }
    public virtual Category Category { get; set; } = null!;

    public DateTime InsertDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateDate { get; set; }
    public EntityStatus Status { get; set; } = EntityStatus.Active;
}