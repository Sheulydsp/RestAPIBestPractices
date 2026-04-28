using RestAPIBestPractices.Domain.Entities.Products;
using RestAPIBestPractices.Application.DTOs;

namespace RestAPIBestPractices.Application.Interfaces.Services;

public interface ICategoryService
{
    Task<int> CreateCategoryAsync(CreateCategoryDto dto);
}


