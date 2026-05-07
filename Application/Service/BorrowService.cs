using Application.DTOs.Borrows;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Application.Results;
using Domain.Enteties;

namespace Application.Service;

public class BorrowService : IBorrowService
{
    private readonly IBorrowRepository _borrowRepository;

    public BorrowService(IBorrowRepository borrowRepository)
    {
        _borrowRepository = borrowRepository;
    }

    public async Task<Result<BorrowDto>> CreateBorrowAsync(CreateBorrowDto dto)
    {
        var borrow = new Borrow
        {
            BookId = dto.BookId,
            MemberId = dto.MemberId,
            BorrowDate = dto.BorrowDate,
            ReturnDate = dto.ReturnDate
        };

        await _borrowRepository.AddAsync(borrow);

        var result = new BorrowDto
        {
            Id = borrow.Id,
            BookId = borrow.BookId,
            MemberId = borrow.MemberId
        };

        return Result<BorrowDto>.Success(result);
    }

    public async Task<Result<bool>> DeleteBorrowAsync(int id)
    {
        var borrow = await _borrowRepository.GetByIdAsync(id);

        if (borrow == null)
        {
            return Result<bool>.Failure("Borrow not found");
        }

        await _borrowRepository.DeleteAsync(borrow);

        return Result<bool>.Success(true);
    }

    public async Task<Result<List<BorrowDetailsDto>>> GetActiveAsync()
    {
        var borrows = await _borrowRepository.GetAllAsync();

        var result = borrows
            .Where(x => x.ReturnDate == null)
            .Select(x => new BorrowDetailsDto
            {
                Id = x.Id,
                BookId = x.BookId,
                MemberId = x.MemberId,
                BorrowDate = x.BorrowDate,
                ReturnDate = x.ReturnDate
            }).ToList();

        return Result<List<BorrowDetailsDto>>.Success(result);
    }

    public async Task<Result<List<BorrowDto>>> GetAllBorrowAsync()
    {
        var borrows = await _borrowRepository.GetAllAsync();

        var result = borrows.Select(x => new BorrowDto
        {
            Id = x.Id,
            BookId = x.BookId,
            MemberId = x.MemberId
        }).ToList();

        return Result<List<BorrowDto>>.Success(result);
    }

    public async Task<Result<BorrowDto>> GetBorrowByIdAsync(int id)
    {
        var borrow = await _borrowRepository.GetByIdAsync(id);

        if (borrow == null)
        {
            return Result<BorrowDto>.Failure("Borrow not found");
        }

        var result = new BorrowDto
        {
            Id = borrow.Id,
            BookId = borrow.BookId,
            MemberId = borrow.MemberId
        };

        return Result<BorrowDto>.Success(result);
    }

    public async Task<Result<List<BorrowDetailsDto>>> GetHistoryAsync(int memberId)
    {
        var borrows = await _borrowRepository.GetAllAsync();

        var result = borrows
            .Where(x => x.MemberId == memberId)
            .Select(x => new BorrowDetailsDto
            {
                Id = x.Id,
                BookId = x.BookId,
                MemberId = x.MemberId,
                BorrowDate = x.BorrowDate,
                ReturnDate = x.ReturnDate
            }).ToList();

        return Result<List<BorrowDetailsDto>>.Success(result);
    }

    public async Task<Result<BorrowDto>> UpdateBorrowAsync(int id, UpdateBorrowDto dto)
    {
        var borrow = await _borrowRepository.GetByIdAsync(id);

        if (borrow == null)
        {
            return Result<BorrowDto>.Failure("Borrow not found");
        }

        borrow.BookId = dto.BookId;
        borrow.MemberId = dto.MemberId;
        borrow.BorrowDate = dto.BorrowDate;
        borrow.ReturnDate = dto.ReturnDate;

        await _borrowRepository.UpdateAsync(borrow);

        var result = new BorrowDto
        {
            Id = borrow.Id,
            BookId = borrow.BookId,
            MemberId = borrow.MemberId
        };

        return Result<BorrowDto>.Success(result);
    }
}