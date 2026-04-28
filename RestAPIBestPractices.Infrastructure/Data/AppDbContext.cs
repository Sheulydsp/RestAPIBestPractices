using Microsoft.EntityFrameworkCore;
using RestAPIBestPractices.Domain.Entities.Products;

namespace RestAPIBestPractices.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
}