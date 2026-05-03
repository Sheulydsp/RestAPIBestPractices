using Microsoft.EntityFrameworkCore;
using RestAPIBestPractices.Domain.Entities.Products;
using RestAPIBestPractices.Domain.Interfaces;
using RestAPIBestPractices.Infrastructure.Data;

namespace RestAPIBestPractices.Infrastructure.Repositories
{
    public class BrandRepository : GenericRepository<Brand>, IBrandRepository
    {
        public BrandRepository(AppDbContext context) : base(context)
        {
        }

        // Add this missing method to satisfy the interface
        public async Task<IReadOnlyList<Brand>> GetBrandsBySubCategoryIdAsync(int subCategoryId)
        {
            return await _dbSet
                .Where(x => x.ParentSubCategoryId == subCategoryId)
                .AsNoTracking() // Good practice for read-only lists
                .ToListAsync();
        }
    }
}