using Microsoft.EntityFrameworkCore;
using RestAPIBestPractices.Domain.Entities.Products;
using RestAPIBestPractices.Domain.Interfaces.Repositories;
using RestAPIBestPractices.Infrastructure.Data;

namespace RestAPIBestPractices.Infrastructure.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }
}