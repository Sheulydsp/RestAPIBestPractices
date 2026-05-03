using RestAPIBestPractices.Application.Interfaces.Services;
using RestAPIBestPractices.Application.DTOs;
using RestAPIBestPractices.Domain.Entities.Products;
using RestAPIBestPractices.Domain.Interfaces; // This is where ISubCategoryRepository lives

namespace RestAPIBestPractices.Application.Services;

public class SubCategoryService : ISubCategoryService
{
    private readonly ISubCategoryRepository _repository;

    public SubCategoryService(ISubCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> CreateSubCategoryAsync(CreateSubCategoryDto dto)
    {
        var subCategory = new SubCategory
        {
            Name = dto.Name,
            ParentCategoryId = dto.ParentCategoryId,
            IsActive = true
        };

        var result = await _repository.AddAsync(subCategory);
        return result.Id;
    }
}