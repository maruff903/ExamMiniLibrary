using Application.DTOs.Borrows;
using Application.Results;

namespace Application.Interfaces.IServices;

public interface IBorrowService
{
    Task<Result<BorrowDto>> CreateBorrowAsync(CreateBorrowDto dto);
    Task<Result<List<BorrowDto>>> GetAllBorrowAsync();
    Task<Result<BorrowDto>> GetBorrowByIdAsync(int id);
    Task<Result<BorrowDto>> UpdateBorrowAsync(int id, UpdateBorrowDto dto);
    Task<Result<bool>> DeleteBorrowAsync(int id);
    Task<Result<List<BorrowDetailsDto>>> GetActiveAsync();
    Task<Result<List<BorrowDetailsDto>>> GetHistoryAsync(int memberId);
}
