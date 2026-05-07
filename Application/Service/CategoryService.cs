using Application.DTOs.Books;
using Application.DTOs.Categories;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Application.Results;
using Domain.Enteties;

namespace Application.Service;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<Result<CategoryDto>> CreateCategoryAsync(CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name
        };

        await _categoryRepository.AddAsync(category);

        var result = new CategoryDto
        {
            Id = category.Id,
            Name = category.Name
        };

        return Result<CategoryDto>.Success(result);
    }

    public async Task<Result<bool>> DeleteCategoryAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
        {
            return Result<bool>.Failure("Category not found");
        }

        await _categoryRepository.DeleteAsync(category);

        return Result<bool>.Success(true);
    }

    public async Task<Result<List<CategoryDto>>> GetAllCategoryAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();

        var result = categories.Select(x => new CategoryDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();

        return Result<List<CategoryDto>>.Success(result);
    }

    public async Task<Result<CategoryDto>> GetCategoryByIdAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
        {
            return Result<CategoryDto>.Failure("Category not found");
        }

        var result = new CategoryDto
        {
            Id = category.Id,
            Name = category.Name
        };

        return Result<CategoryDto>.Success(result);
    }

    public async Task<Result<List<CategoryWithBooksDto>>> GetWithBooksAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();

        var result = categories.Select(x => new CategoryWithBooksDto
        {
            CategoryId = x.Id,
            CategoryName = x.Name,
            Books = x.Books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author
            }).ToList()
        }).ToList();

        return Result<List<CategoryWithBooksDto>>.Success(result);
    }

    public async Task<Result<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
        {
            return Result<CategoryDto>.Failure("Category not found");
        }

        category.Name = dto.Name;

        await _categoryRepository.UpdateAsync(category);

        var result = new CategoryDto
        {
            Id = category.Id,
            Name = category.Name
        };

        return Result<CategoryDto>.Success(result);
    }
}