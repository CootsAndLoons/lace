using System.ComponentModel.DataAnnotations;

namespace Lace.Domain.Users;

public record class RegisterDTO
{
    [Required, EmailAddress]
    public required string Email { get; set; }
    [Required]
    public required string Password { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Location { get; set; }
    public string? Occupation { get; set; }
    public CommunicationPreference? ComPreference { get; set; }
}
