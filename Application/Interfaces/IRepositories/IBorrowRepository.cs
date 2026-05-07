using Domain.Enteties;

namespace Application.Interfaces.IRepositories;

public interface IBorrowRepository
{
    Task<List<Borrow>> GetAllAsync();
    Task<Borrow> GetByIdAsync(int id);
    Task AddAsync(Borrow borrow);
    Task UpdateAsync(Borrow borrow);
    Task DeleteAsync(Borrow borrow);
}
