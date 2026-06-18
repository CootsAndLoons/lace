using System.ComponentModel.DataAnnotations;

namespace Lace.Domain.Users;

public record class RegisterDTO
{
    [Required, EmailAddress]
    public required string Email { get; set; }
    [Required]
    public required string Password { get; set; }
}
