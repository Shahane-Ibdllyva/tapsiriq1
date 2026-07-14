using Application.DTOs.Category;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
    Task<CategoryDto?> GetCategoryByIdAsync(int id);
    Task CreateCategoryAsync(CreateCategoryDto dto);
    Task UpdateCategoryAsync(UpdateCategoryDto dto);
    Task DeleteCategoryAsync(int id);

}