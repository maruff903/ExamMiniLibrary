using Application.DTOs.Reports;
using Application.Results;

namespace Application.Interfaces.IServices;

public interface IReportService
{
      Task<Result<List<MonthlyBorrowDto>>> GetMonthlyBorrowsAsync();
}

