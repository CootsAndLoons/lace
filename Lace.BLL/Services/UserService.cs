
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
        var user = new LaceUser
        {
            Email = registerUser.Email,
            PasswordHash = LaceUser.HashPassword(registerUser.Password),
        };
        await _userRepo.Insert(user);
    }
    public async Task<LaceUser> Read(int id)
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
    public async Task Update(LaceUser user)
    {
        await _userRepo.Update(user);
    }
    public async Task<string?> CheckLoginCredentials(LoginDTO loginDTO)
    {
        if (string.IsNullOrWhiteSpace(loginDTO.Email) || string.IsNullOrWhiteSpace(loginDTO.Password))
            return null;

        LoginResultDTO? loginResult = await _userRepo.GetUserIDAndPasswordHash(loginDTO.Email);
        if (loginResult is null || !await LaceUser.VerifyPassword(loginDTO.Password, loginResult.PasswordHash))
            return null;
        return Convert.ToString(loginResult.UserId);
    }
}
