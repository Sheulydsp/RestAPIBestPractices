using RestAPIBestPractices.Application.Interfaces.Services;
using RestAPIBestPractices.Application.DTOs;
using RestAPIBestPractices.Domain.Entities.Products;
using RestAPIBestPractices.Domain.Interfaces.Repositories;

namespace RestAPIBestPractices.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> CreateCategoryAsync(CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            IsActive = true
        };

        var result = await _repository.AddAsync(category);
        return result.Id;
    }
}