namespace Application.DTOs.Books;

public class BookBarrowHistoryDto
{
    public int BorrowId { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } ="";
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}
