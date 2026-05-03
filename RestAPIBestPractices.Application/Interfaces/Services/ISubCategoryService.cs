using RestAPIBestPractices.Application.DTOs;

namespace RestAPIBestPractices.Application.Interfaces.Services;

public interface ISubCategoryService
{
    Task<int> CreateSubCategoryAsync(CreateSubCategoryDto dto);
}