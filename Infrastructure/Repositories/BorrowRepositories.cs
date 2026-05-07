using Application.Interfaces.IRepositories;
using Domain.Enteties;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BorrowRepository : IBorrowRepository
{
    private readonly ApplicationDbContext _context;

    public BorrowRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Borrow>> GetAllAsync()
    {
        return await _context.Borrows.ToListAsync();
    }

    public async Task<Borrow?> GetByIdAsync(int id)
    {
        return await _context.Borrows
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(Borrow borrow)
    {
        await _context.Borrows.AddAsync(borrow);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Borrow borrow)
    {
        _context.Borrows.Update(borrow);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Borrow borrow)
    {
        _context.Borrows.Remove(borrow);
        await _context.SaveChangesAsync();
    }
}