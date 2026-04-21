
using Lace.DAL;
using Lace.Model.Users;

namespace Lace.BAL;

public class UserService
{
    private readonly UserRepository _userRepo;
    public UserService(UserRepository userRepository)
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
}