using System.ComponentModel.DataAnnotations;

namespace Lace.Domain.Users;

public record class LoginResultDTO
{
    [Required]
    public required int UserID { get; set; }
    [Required]
    public required string PasswordHash { get; set; }

}
