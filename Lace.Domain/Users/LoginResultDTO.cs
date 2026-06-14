using System.ComponentModel.DataAnnotations;

namespace Lace.Domain.Users;

public record class LoginResultDTO
{
    [Required]
    public required int UserId { get; set; }
    [Required]
    public required string PasswordHash { get; set; }

}
