namespace Application.DTOs.Members;

public class TopReaderDto
{
    public int MemberId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int TotalBorrows { get; set; }
}
