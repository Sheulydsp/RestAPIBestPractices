using RestAPIBestPractices.Domain.Entities.Products;

namespace RestAPIBestPractices.Domain.Interfaces
{
    public interface ISubCategoryRepository : IGenericRepository<SubCategory>
    {
        // Add only SubCategory-specific methods here.
        // Example: If you need to find all subcategories for one main category:
        Task<IReadOnlyList<SubCategory>> GetByCategoryIdAsync(int categoryId);
    }
}