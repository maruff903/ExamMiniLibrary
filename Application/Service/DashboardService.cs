using Application.DTOs.Dashboard;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Application.Results;

namespace Application.Service;

public class DashboardService : IDashboardService
{
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IBorrowRepository _borrowRepository;
    private readonly ICategoryRepository _categoryRepository;

    public DashboardService(
        IBookRepository bookRepository,
        IMemberRepository memberRepository,
        IBorrowRepository borrowRepository,
        ICategoryRepository categoryRepository)
    {
        _bookRepository = bookRepository;
        _memberRepository = memberRepository;
        _borrowRepository = borrowRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<Result<DashboardStatisticsDto>> GetStatisticsAsync()
    {
        var books = await _bookRepository.GetAllAsync();
        var members = await _memberRepository.GetAllAsync();
        var borrows = await _borrowRepository.GetAllAsync();
        var categories = await _categoryRepository.GetAllAsync();

        var result = new DashboardStatisticsDto
        {
            TotalBooks = books.Count,
            TotalMembers = members.Count,
            TotalRevenue = borrows.Count,
            ActiveBorrows = borrows.Count(x => x.ReturnDate == null),
            
        };

        return Result<DashboardStatisticsDto>.Success(result);
    }
}
