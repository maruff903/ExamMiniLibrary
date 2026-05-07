using Application.DTOs.Categories;
using Application.Results;

namespace Application.Interfaces.IServices;

public interface ICategoryService
{
    Task<Result<CategoryDto>> CreateCategoryAsync(CreateCategoryDto dto);
    Task<Result<List<CategoryDto>>> GetAllCategoryAsync();
    Task<Result<CategoryDto>> GetCategoryByIdAsync(int id);
    Task<Result<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryDto dto);
    Task<Result<bool>> DeleteCategoryAsync(int id);
    Task<Result<List<CategoryWithBooksDto>>> GetWithBooksAsync();
}
