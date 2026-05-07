using Application.DTOs.Books;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Application.Pagination;
using Application.Results;
using Domain.Enteties;

namespace Application.Service;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<Result<BookDto>> CreateBookAsync(CreateBookDto dto)
    {
        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            CategoryId = dto.CategoryId,
            PublishedYear = dto.PublishedYear
        };

        await _bookRepository.AddAsync(book);

        var result = new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author
        };

        return Result<BookDto>.Success(result);
    }

    public async Task<Result<bool>> DeleteBookAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book == null)
        {
            return Result<bool>.Failure("Book not found");
        }

        await _bookRepository.DeleteAsync(book);

        return Result<bool>.Success(true);
    }

    public async Task<Result<PagedResult<BookDto>>> GetAllBookAsync(BookFilterDto filter)
    {
        var books = await _bookRepository.GetAllAsync();

        var result = books.Select(x => new BookDto
        {
            Id = x.Id,
            Title = x.Title,
            Author = x.Author
        }).ToList();

        var paged = new PagedResult<BookDto>
        {
            Items = result,
            TotalCount = result.Count
        };

        return Result<PagedResult<BookDto>>.Success(paged);
    }

    public async Task<Result<BookDto>> GetBookByIdAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book == null)
        {
            return Result<BookDto>.Failure("Book not found");
        }

        var result = new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author
        };

        return Result<BookDto>.Success(result);
    }

    public async Task<Result<BookDetailsDto>> GetBookDetailsAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book == null)
        {
            return Result<BookDetailsDto>.Failure("Book not found");
        }

        var result = new BookDetailsDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            PublishedYear = book.PublishedYear
        };

        return Result<BookDetailsDto>.Success(result);
    }

    public async Task<Result<BookStatisticsDto>> GetBookStatisticsAsync()
    {
        var books = await _bookRepository.GetAllAsync();

        var statistics = new BookStatisticsDto
        {
            TotalBooks = books.Count
        };

        return Result<BookStatisticsDto>.Success(statistics);
    }

    public async Task<Result<List<TopBorrowedBookDto>>> GetTopBorrowedAsync()
    {
        var books = await _bookRepository.GetAllAsync();

        var result = books.Select(x => new TopBorrowedBookDto
        {
            BookTitle = x.Title,

        }).ToList();

        return Result<List<TopBorrowedBookDto>>.Success(result);
    }

    public async Task<Result<BookDto>> UpdateBookAsync(int id, UpdateBookDto dto)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book == null)
        {
            return Result<BookDto>.Failure("Book not found");
        }

        book.Title = dto.Title;
        book.Author = dto.Author;
        book.CategoryId = dto.CategoryId;
        book.PublishedYear = dto.PublishedYear;

        await _bookRepository.UpdateAsync(book);

        var result = new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author
        };

        return Result<BookDto>.Success(result);
    }
}