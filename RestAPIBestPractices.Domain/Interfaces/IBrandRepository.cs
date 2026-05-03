using RestAPIBestPractices.Domain.Entities.Products;

namespace RestAPIBestPractices.Domain.Interfaces
{
    public interface IBrandRepository : IGenericRepository<Brand>
    {
        // Example of a specific method for Brand
        Task<IReadOnlyList<Brand>> GetBrandsBySubCategoryIdAsync(int subCategoryId);
    }
}