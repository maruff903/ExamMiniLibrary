using Application.DTOs.Books;
using Application.Pagination;
using Application.Results;

namespace Application.Interfaces.IServices;

public interface IBookService
{
    Task<Result<BookDto>> CreateBookAsync(CreateBookDto dto);
    Task<Result<PagedResult<BookDto>>> GetAllBookAsync(BookFilterDto filter);
    Task<Result<BookDto>> GetBookByIdAsync(int id);
    Task<Result<BookDto>> UpdateBookAsync(int id, UpdateBookDto dto);
    Task<Result<bool>> DeleteBookAsync(int id);
    Task<Result<BookStatisticsDto>> GetBookStatisticsAsync();
    Task<Result<List<TopBorrowedBookDto>>> GetTopBorrowedAsync();
    Task<Result<BookDetailsDto>> GetBookDetailsAsync(int id);
}
