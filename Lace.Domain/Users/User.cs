using System;
using System.ComponentModel.DataAnnotations;
using BCryptTool = BCrypt.Net.BCrypt;
namespace Lace.Domain.Users;

public abstract class User
{
    public int UserID { get; set; }
    [Required, EmailAddress]
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }

    public static string HashPassword(string password)
    {
        return BCryptTool.HashPassword(password);
    }

    public bool VerifyPassword(string password)
    {
        if (!BCryptTool.Verify(password, PasswordHash))
        {
            return false;
        }
        return true;
    }
}
