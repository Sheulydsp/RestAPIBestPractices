using RestAPIBestPractices.Domain.Entities.Products;

namespace RestAPIBestPractices.Domain.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<Category> AddAsync(Category category);
        Task<IReadOnlyList<Category>> GetAllAsync();
        Task<Category> GetCategoryWithSubCategoriesAsync(int id);
        Task<IReadOnlyList<Category>> GetActiveCategoriesAsync();
    }
}