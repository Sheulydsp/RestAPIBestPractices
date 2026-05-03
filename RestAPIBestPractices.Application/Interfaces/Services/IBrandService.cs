using RestAPIBestPractices.Application.DTOs;

namespace RestAPIBestPractices.Application.Interfaces.Services;

public interface IBrandService
{
    Task<int> CreateBrandAsync(CreateBrandDto dto);
}