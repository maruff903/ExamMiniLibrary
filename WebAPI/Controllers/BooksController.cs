using Application.DTOs.Books;
using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : BaseApiController
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBookDto dto)
    {
        var result = await _bookService.CreateBookAsync(dto);
        return CreatedFromResult(result, nameof(GetById), book => new { id = book.Id });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] BookFilterDto filter)
    {
        var result = await _bookService.GetAllBookAsync(filter);
        return FromResult(result);
    }

    [HttpGet("filter")]
    public async Task<IActionResult> Filter([FromQuery] BookFilterDto filter)
    {
        var result = await _bookService.GetAllBookAsync(filter);
        return FromResult(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _bookService.GetBookByIdAsync(id);
        return FromResult(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateBookDto dto)
    {
        var result = await _bookService.UpdateBookAsync(id, dto);
        return FromResult(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _bookService.DeleteBookAsync(id);
        return NoContentFromResult(result);
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> Statistics()
    {
        var result = await _bookService.GetBookStatisticsAsync();
        return FromResult(result);
    }

    [HttpGet("top-borrowed")]
    public async Task<IActionResult> TopBorrowed()
    {
        var result = await _bookService.GetTopBorrowedAsync();
        return FromResult(result);
    }

    [HttpGet("details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var result = await _bookService.GetBookDetailsAsync(id);
        return FromResult(result);
    }
}
