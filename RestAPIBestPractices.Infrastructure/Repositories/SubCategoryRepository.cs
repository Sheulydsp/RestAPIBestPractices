using Microsoft.EntityFrameworkCore;
using RestAPIBestPractices.Domain.Entities.Products;
using RestAPIBestPractices.Domain.Interfaces;
using RestAPIBestPractices.Infrastructure.Data;

namespace RestAPIBestPractices.Infrastructure.Repositories
{
    public class SubCategoryRepository : GenericRepository<SubCategory>, ISubCategoryRepository
    {
        public SubCategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<SubCategory>> GetByCategoryIdAsync(int categoryId)
        {
            return await _dbSet
                .Where(x => x.ParentCategoryId == categoryId)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}