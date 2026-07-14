using Application.DTOs;
using Domain.Entities;

namespace Application.Services;

public interface IProductService
{
    Task<int> CreateProductWithDetailsAsync(ProductCreateDto dto);
    Task<int> CreateProductWithCategoriesAsync(ProductCreateDto dto);
    Task<UpdateProductWithCategoryDto> UpdateProductWithCategoriesAsync(UpdateProductWithCategoryDto dto);
    IQueryable<ProductWithCategoryView> GetProductWithCategoryQueryable();

}