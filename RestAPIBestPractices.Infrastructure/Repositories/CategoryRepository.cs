using Microsoft.EntityFrameworkCore;
using RestAPIBestPractices.Application.Interfaces.Repositories;
using RestAPIBestPractices.Domain.Entities.Products;
using RestAPIBestPractices.Infrastructure.Data;

namespace RestAPIBestPractices.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Category> AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }
}