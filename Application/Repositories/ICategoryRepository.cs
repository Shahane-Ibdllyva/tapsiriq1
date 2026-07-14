using Domain.Entities;
using Application.Repositories; 


namespace Domain.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    
    Task<List<Category>> GetAllActiveAsync();
    Task<bool> CheckDuplicateAsync(string categoryName);

}