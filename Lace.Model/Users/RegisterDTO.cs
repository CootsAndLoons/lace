using System.ComponentModel.DataAnnotations;

namespace Lace.Model.Users;

public record class RegisterDTO
{
    [Required, EmailAddress]
    public required string Email { get; set; }
    [Required]
    public required string Password { get; set; }
    [Required]
    public bool isExtended { get; set; }
}
