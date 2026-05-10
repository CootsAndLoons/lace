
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
    public async Task Delete(int id)
    {
        await _userRepo.Delete(id);
    }
    public async Task Update(ExtendedUser user)
    {
        await _userRepo.Update(user);
    }
    public async Task<string> CheckLoginCredentials(string email, string password)
    {
        LoginResultDTO loginResult = await _userRepo.GetUserIDAndPasswordHash(email);
        if (loginResult is null || !await User.VerifyPassword(password, loginResult.PasswordHash))
            return "0";
        return Convert.ToString(loginResult.UserID);
    }
}