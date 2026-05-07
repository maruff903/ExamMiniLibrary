using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : BaseApiController
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("monthly-borrows")]
    public async Task<IActionResult> MonthlyBorrows()
    {
        var result = await _reportService.GetMonthlyBorrowsAsync();
        return FromResult(result);
    }
}
