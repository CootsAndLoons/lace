using System.ComponentModel.DataAnnotations;

namespace Lace.Model.Users;

public record class LoginDTO
{
    [Required, EmailAddress]
    public required string Email { get; set; }
    [Required]
    public required string Password { get; set; }
}
