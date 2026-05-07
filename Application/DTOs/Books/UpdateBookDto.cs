using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Books;

public class UpdateBookDto
{
    
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Author { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "1000000")]
    public decimal Price { get; set; }

    [Range(1000, 2100)]
    public int PublishedYear { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}
