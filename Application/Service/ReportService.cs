using Application.DTOs.Reports;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Application.Results;

namespace Application.Service;

public class ReportService : IReportService
{
    private readonly IBorrowRepository _borrowRepository;

    public ReportService(IBorrowRepository borrowRepository)
    {
        _borrowRepository = borrowRepository;
    }

    public async Task<Result<List<MonthlyBorrowDto>>> GetMonthlyBorrowsAsync()
    {
        var borrows = await _borrowRepository.GetAllAsync();

        var result = borrows
            .Where(x => x.BorrowDate.HasValue)
            .GroupBy(x => new
            {
                x.BorrowDate!.Value.Year,
                x.BorrowDate.Value.Month
            })
            .Select(x => new MonthlyBorrowDto
            {
                Month = $"{x.Key.Year:D4}-{x.Key.Month:D2}",
                Count = x.Count()
            })
            .OrderBy(x => x.Month)
            .ToList();

        return Result<List<MonthlyBorrowDto>>.Success(result);
    }
}
