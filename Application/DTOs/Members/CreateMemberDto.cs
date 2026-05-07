using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Members;

public class CreateMemberDto
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    public DateTime? RegisteredAt { get; set; }
}
