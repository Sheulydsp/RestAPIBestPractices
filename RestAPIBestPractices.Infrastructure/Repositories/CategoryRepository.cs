using Microsoft.EntityFrameworkCore;
using RestAPIBestPractices.Domain.Entities.Products;
using RestAPIBestPractices.Domain.Interfaces;
using RestAPIBestPractices.Infrastructure.Data;

namespace RestAPIBestPractices.Infrastructure.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }

    // Best Practice: Get a Category and all its linked SubCategories
    public async Task<Category> GetCategoryWithSubCategoriesAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Children) // This loads the SubCategories automatically
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    // If you just want all active top-level categories
    public async Task<IReadOnlyList<Category>> GetActiveCategoriesAsync()
    {
        return await _dbSet
            .Where(c => c.IsActive)
            .AsNoTracking()
            .ToListAsync();
    }
}