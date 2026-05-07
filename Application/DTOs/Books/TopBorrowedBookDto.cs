namespace Application.DTOs.Books;

public class TopBorrowedBookDto
{
    public string BookTitle { get; set; }=string.Empty;
    public int TotalBorrows { get; set; }
}
