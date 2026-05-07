using Application.DTOs.Books;

namespace Application.DTOs.Categories;

public class CategoryWithBooksDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
    public List<BookDto> Books = [];
}
