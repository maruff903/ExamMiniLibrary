using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Borrows;

public class CreateBorrowDto
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }

    [Range(1, int.MaxValue)]
    public int MemberId { get; set; }

    public DateTime? BorrowDate { get; set; }

    public DateTime? ReturnDate { get; set; }
}
