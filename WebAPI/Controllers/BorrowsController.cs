using Application.DTOs.Borrows;
using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowsController : BaseApiController
{
    private readonly IBorrowService _borrowService;

    public BorrowsController(IBorrowService borrowService)
    {
        _borrowService = borrowService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBorrowDto dto)
    {
        var result = await _borrowService.CreateBorrowAsync(dto);
        return CreatedFromResult(result, nameof(GetById), borrow => new { id = borrow.Id });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _borrowService.GetAllBorrowAsync();
        return FromResult(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _borrowService.GetBorrowByIdAsync(id);
        return FromResult(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateBorrowDto dto)
    {
        var result = await _borrowService.UpdateBorrowAsync(id, dto);
        return FromResult(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _borrowService.DeleteBorrowAsync(id);
        return NoContentFromResult(result);
    }

    [HttpGet("active")]
    public async Task<IActionResult> Active()
    {
        var result = await _borrowService.GetActiveAsync();
        return FromResult(result);
    }

    [HttpGet("history")]
    public async Task<IActionResult> History([FromQuery] int memberId)
    {
        var result = await _borrowService.GetHistoryAsync(memberId);
        return FromResult(result);
    }
}
