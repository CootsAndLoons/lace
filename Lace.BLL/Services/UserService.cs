
using Lace.Domain.Users;

namespace Lace.BLL;

public class UserService
{
    private readonly IUserRepository _userRepo;
    public UserService(IUserRepository userRepository)
    {
        _userRepo = userRepository;
    }

    public async Task Insert(RegisterDTO registerUser)
    {
        var user = new ExtendedUser
        {
            Email = registerUser.Email,
            PasswordHash = User.HashPassword(registerUser.Password),
            DateOfBirth = registerUser.DateOfBirth,
            Location = registerUser.Location,
            Occupation = registerUser.Occupation,
            ComPreference = registerUser.ComPreference
        };
        await _userRepo.Insert(user);
    }
    public async Task<ExtendedUser> Read(int id)
    {
        return await _userRepo.Read(id);
    }
    public async Task<bool> CheckEmail(string email)
    {
        if (await _userRepo.CheckEmail(email) > 0)
        {
            return false;
        }
        return true;
    }
}