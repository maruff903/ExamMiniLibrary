using Application.DTOs.Members;
using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : BaseApiController
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMemberDto dto)
    {
        var result = await _memberService.CreateMemberAsync(dto);
        return CreatedFromResult(result, nameof(GetById), member => new { id = member.Id });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _memberService.GetAllMemberAsync();
        return FromResult(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _memberService.GetMemberByIdAsync(id);
        return FromResult(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateMemberDto dto)
    {
        var result = await _memberService.UpdateMemberAsync(id, dto);
        return FromResult(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _memberService.DeleteMemberAsync(id);
        return NoContentFromResult(result);
    }

    [HttpGet("top-readers")]
    public async Task<IActionResult> TopReaders()
    {
        var result = await _memberService.GetTopReadersAsync();
        return FromResult(result);
    }
}
