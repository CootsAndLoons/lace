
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
        if (registerUser.isExtended != true)
        {
            var user = new NormalUser
            {
                Email = registerUser.Email,
                PasswordHash = User.HashPassword(registerUser.Password)
            };
            await _userRepo.Insert(user);

        }


    }


}
