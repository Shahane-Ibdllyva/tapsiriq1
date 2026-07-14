using Application.DTOs;
using Application.Repositories;
using Domain.Entities;
using Domain.Models;

namespace Domain.Repositories;

public interface IProductRepository: IRepository<Product>
{
   
    Task<int> ExecuteProductProcedureAsync(ProductCreateDto dto);
    Task<bool> CheckDuplicateAsync(string productName);
    Task<bool> AssignCategoriesToProductAsync(int productId, List<int> categoryIds);
    Task<List<int>> UpdateProductCategoriesAsync(int productId, List<int> categoryIds);
    IQueryable<ProductWithCategoryView> GetProductWithCategoryQueryable();
}