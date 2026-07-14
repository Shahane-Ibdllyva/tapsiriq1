using Application.DTOs.Category;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Models;
using Domain.Repositories;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
    {
        var categories = await _categoryRepository.GetAllActiveAsync();
        return _mapper.Map<IEnumerable<CategoryDto>>(categories);
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null || category.Status == EntityStatus.Deleted)
            throw new NotFoundException($"ID-si {id} olan kateqoriya sistemdə tapılmadı!");

        return _mapper.Map<CategoryDto>(category);
    }

    public async Task CreateCategoryAsync(CreateCategoryDto dto)
    {
      
        var categories = await _categoryRepository.GetAllActiveAsync();
        var isDuplicate = categories.Any(c => c.Name.ToLower() == dto.Name.ToLower());

        if (isDuplicate)
        {
            throw new Exception("Bu adda kateqoriya artıq mövcuddur!");
        }

        var entity = _mapper.Map<Category>(dto);
        entity.Status = EntityStatus.Active;
        entity.InsertDate = DateTime.UtcNow;

        await _categoryRepository.AddAsync(entity);
        await _categoryRepository.SaveChangesAsync();
    }

    

 

    public async Task UpdateCategoryAsync(UpdateCategoryDto dto)
    {
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category == null || category.Status == EntityStatus.Deleted)
            throw new NotFoundException($"Yenilənəcək {dto.CategoryId} ID-li kateqoriya tapılmadı!");

        _mapper.Map(dto, category);
        category.UpdateDate = DateTime.UtcNow;

        _categoryRepository.Update(category);
        await _categoryRepository.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null || category.Status == EntityStatus.Deleted)
            throw new NotFoundException($"Silinəcək {id} ID-li kateqoriya tapılmadı!");

        // Soft Delete
        category.Status = EntityStatus.Deleted;
        category.UpdateDate = DateTime.UtcNow;

        _categoryRepository.Update(category);
        await _categoryRepository.SaveChangesAsync();
    }
}