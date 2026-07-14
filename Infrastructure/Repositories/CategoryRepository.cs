using Domain.Entities;
using Domain.Models;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Category>> GetAllActiveAsync()
    {
        return await _dbSet
            .Where(c => c.Status == EntityStatus.Active)
            .ToListAsync();
    }

   

    public async Task<bool> CheckDuplicateAsync(string CategoryName)
    {
        return await _context.Categories.AnyAsync(p => p.Name.ToLower() == CategoryName.ToLower());
    }
}