namespace RestAPIBestPractices.Application.Interfaces.Repositories;

using RestAPIBestPractices.Domain.Entities.Products;

public interface ICategoryRepository
{
    Task<Category> AddAsync(Category category);
    Task<List<Category>> GetAllAsync();
}