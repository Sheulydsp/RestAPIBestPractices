using RestAPIBestPractices.Application.Interfaces.Services;
using RestAPIBestPractices.Application.DTOs;
using RestAPIBestPractices.Domain.Entities.Products;
using RestAPIBestPractices.Domain.Interfaces;
public class BrandService : IBrandService
{
    private readonly IBrandRepository _repository;

    public BrandService(IBrandRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> CreateBrandAsync(CreateBrandDto dto)
    {
        var brand = new Brand
        {
            Name = dto.Name,
            LogoUrl = dto.LogoUrl,
            ParentSubCategoryId = dto.ParentSubCategoryId, // Linking to SubCategory
            IsActive = true
        };

        var result = await _repository.AddAsync(brand);
        return result.Id;
    }
}