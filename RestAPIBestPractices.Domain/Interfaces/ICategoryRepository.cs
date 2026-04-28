using RestAPIBestPractices.Domain.Entities.Products;

namespace RestAPIBestPractices.Domain.Interfaces.Repositories
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<Category> AddAsync(Category category);
        Task<IReadOnlyList<Category>> GetAllAsync();
    }
}