namespace Application.DTOs.Books;

public class BookDetailsDto
{
    public int Id { get; set; }
    public string Title { get; set; }=string.Empty;
    public string? Author { get; set; }
    public decimal Price { get; set; }
    public int PublishedYear { get; set; }
    public string Category { get; set; } = string.Empty;
    public List<BookBarrowHistoryDto> Borrows = new List<BookBarrowHistoryDto>();
}
