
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
    public async Task<string?> CheckLoginCredentials(LoginDTO loginDTO)
    {
        if (string.IsNullOrWhiteSpace(loginDTO.Email) || string.IsNullOrWhiteSpace(loginDTO.Password))
            return null;

        LoginResultDTO? loginResult = await _userRepo.GetUserIDAndPasswordHash(loginDTO.Email);
        if (loginResult is null || !await User.VerifyPassword(loginDTO.Password, loginResult.PasswordHash))
            return null;
        return Convert.ToString(loginResult.UserID);
    }
}