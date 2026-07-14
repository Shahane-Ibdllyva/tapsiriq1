using Application.DTOs;
using Application.Repositories;
using Domain.Entities;
using Domain.Models;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Infrastructure.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    private readonly AppDbContext _context;
    
    public ProductRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public IQueryable<ProductWithCategoryView> GetProductWithCategoryQueryable()
    {
        return _context.ProductWithCategoryViews.AsNoTracking();
    }

    public async Task<int> ExecuteProductProcedureAsync(ProductCreateDto dto)
    {
        // Standart Input Parametrləri
        var nameParam = new SqlParameter("@ProductName", SqlDbType.NVarChar, 100) { Value = dto.Name };
        var priceParam = new SqlParameter("@ProductPrice", SqlDbType.Decimal) { Value = dto.Price, Precision = 18, Scale = 2 };
        var descParam = new SqlParameter("@Description", SqlDbType.NVarChar) { Value = dto.Description ?? (object)DBNull.Value };
        var colorParam = new SqlParameter("@Color", SqlDbType.NVarChar, 50) { Value = dto.Color ?? (object)DBNull.Value };
        var stockParam = new SqlParameter("@StockQuantity", SqlDbType.Int) { Value = dto.StockQuantity };

        // ƏSAS HİSSƏ: Output Parametrinin tənzimlənməsi
        var outputIdParam = new SqlParameter("@NewProductId", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output // SQL-ə bunun output olduğunu bildiririk
        };

        // SQL sorğusuna OUTPUT sözünü mütləq əlavə edirik
        await _context.Database.ExecuteSqlRawAsync(
            "EXEC sp_AddProductWithDetails @ProductName, @ProductPrice, @Description, @Color, @StockQuantity, @NewProductId OUTPUT",
            nameParam, priceParam, descParam, colorParam, stockParam, outputIdParam
        );

        // Prosedur icra olunduqdan sonra output parametrin daxilindəki dəyəri oxuyub geri qaytarırıq
        return (int)outputIdParam.Value;
    }


    public async Task<bool> AssignCategoriesToProductAsync(int productId, List<int> categoryIds)
    {
        if (categoryIds == null || !categoryIds.Any())
            return false;

        int addedCount = 0;

        foreach (var categoryId in categoryIds)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == categoryId && c.Status == EntityStatus.Active);

            if (!categoryExists)
            {
                continue;
            }

            var isAlreadyAssigned = await _context.ProductCategories
                .AnyAsync(pc => pc.ProductId == productId && pc.CategoryId == categoryId);

            if (isAlreadyAssigned)
            {
                continue;
            }

            var productCategory = new ProductCategory
            {
                ProductId = productId,
                CategoryId = categoryId,
                InsertDate = DateTime.UtcNow,
                Status = EntityStatus.Active,
            };

            await _context.ProductCategories.AddAsync(productCategory);
            addedCount++;
        }

        if (addedCount > 0)
        {
            var affectedRows = await _context.SaveChangesAsync();
            return affectedRows > 0;
        }

        return false;
    }


    public async Task<List<int>> UpdateProductCategoriesAsync(int productId, List<int> categoryIds)
    {
        var successfullyAssignedIds = new List<int>();
        if (categoryIds == null) return successfullyAssignedIds;

        // 1. Validasiya: Yalnız mövcud və aktiv kateqoriyaları tapırıq
        var validCategoryIds = await _context.Categories
            .Where(c => categoryIds.Contains(c.Id) && c.Status == EntityStatus.Active)
            .Select(c => c.Id)
            .ToListAsync();

        // 2. Bu məhsula aid keçid cədvəlindəki bütün əlaqələri çəkirik
        var currentConnections = await _context.ProductCategories
            .Where(pc => pc.ProductId == productId)
            .ToListAsync();

        currentConnections ??= new List<ProductCategory>();
        var currentCategoryIds = currentConnections.Select(pc => pc.CategoryId).ToList();

        // 3. SİLİNMƏ: Bazada var, amma gələn yeni siyahıda yoxdursa -> Deactive edirik
        var connectionsToRemove = currentConnections
            .Where(pc => !validCategoryIds.Contains(pc.CategoryId))
            .ToList();

        foreach (var conn in connectionsToRemove)
        {
            if (conn != null)
            {
                conn.Status = EntityStatus.Deleted;
                conn.UpdateDate = DateTime.UtcNow;
                continue; // 🌟 İstədiyin continue: İşimiz bitdi, növbəti silinəcək elementə keçsin
            }
        }

        // 4. ƏLAVƏ ETME VƏ SAXLAMA
        foreach (var categoryId in validCategoryIds)
        {
            // ŞƏRT A: Əgər artıq bazada bu əlaqə mövcuddursa
            if (currentCategoryIds.Contains(categoryId))
            {
                var existingConn = currentConnections.FirstOrDefault(pc => pc.CategoryId == categoryId);

                if (existingConn != null)
                {
                    if (existingConn.Status == EntityStatus.Active)
                    {
                        successfullyAssignedIds.Add(categoryId);
                        continue; // Dəyişiklik yoxdur, saxla və növbəti ID-yə keç
                    }
                    else
                    {
                        existingConn.Status = EntityStatus.Active;
                        existingConn.UpdateDate = DateTime.UtcNow;
                        successfullyAssignedIds.Add(categoryId);
                        continue; // Aktiv etdik, növbəti ID-yə keç
                    }
                }
            }

            // ŞƏRT B: Tamamilə yeni əlaqədirsə -> Yeni sətir yaradılır
            var newConnection = new ProductCategory
            {
                ProductId = productId,
                CategoryId = categoryId,
                InsertDate = DateTime.UtcNow,
                Status = EntityStatus.Active
            };

            await _context.ProductCategories.AddAsync(newConnection);
            successfullyAssignedIds.Add(categoryId);
        }

        // 5. Dəyişiklikləri bazaya tək sorğuda geyindiririk
        await _context.SaveChangesAsync();

        return successfullyAssignedIds;
    }
    public async Task<bool> CheckDuplicateAsync(string productName)
    {
        return await _context.Products.AnyAsync(p => p.Name.ToLower() == productName.ToLower());
    }
}