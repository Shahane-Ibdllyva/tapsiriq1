using Application.DTOs;
using Application.Exceptions;
using Application.Services;
using Domain.Entities;
using Domain.Models;
using Domain.Repositories;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public IQueryable<ProductWithCategoryView> GetProductWithCategoryQueryable()
    {
        return _productRepository.GetProductWithCategoryQueryable();
    }
    public async Task<int> CreateProductWithDetailsAsync(ProductCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new BadRequestException("Məhsul adı boş ola bilməz.");

        var productExists = await _productRepository.CheckDuplicateAsync(dto.Name);
        if (productExists)
            throw new ConflictException($"Sistemdə '{dto.Name}' adlı məhsul artıq mövcuddur!");

        // Repository-dən gələn yeni ID-ni tutub yuxarı ötürürük
        int newProductId = await _productRepository.ExecuteProductProcedureAsync(dto);
        return newProductId;
    }

    public async Task<int> CreateProductWithCategoriesAsync(ProductCreateDto dto)
    {
        var isDuplicate = await _productRepository.CheckDuplicateAsync(dto.Name);
        if (isDuplicate)
        {
            throw new Exception("Bu adda məhsul artıq mövcuddur!");
        }

        int newProductId = await _productRepository.ExecuteProductProcedureAsync(dto);

        if (dto.CategoryIds != null && dto.CategoryIds.Any())
        {
            await _productRepository.AssignCategoriesToProductAsync(newProductId, dto.CategoryIds);
        }

        return newProductId;
    }

    public async Task<UpdateProductWithCategoryDto> UpdateProductWithCategoriesAsync(UpdateProductWithCategoryDto dto)
    {
        // 1. Məhsulun sistemdə aktiv olub-olmadığını sadəcə yoxlayırıq
        var product = await _productRepository.GetByIdAsync(dto.Id);
        if (product == null || product.Status != EntityStatus.Active)
            throw new Exception("Məhsul tapılmadı!");

        if (dto.CategoryIds != null)
        {
            var realUpdatedIds = await _productRepository.UpdateProductCategoriesAsync(product.Id, dto.CategoryIds);

            dto.CategoryIds = realUpdatedIds;
        }

        return dto;
    }

}