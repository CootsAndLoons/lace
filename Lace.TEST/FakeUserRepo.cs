using Lace.BLL;
using Lace.Domain.Users;

public class FakeUserRepo : IUserRepository
{
    private List<LaceUser> _users = new();
    private int _nextId = 1;

    public Task Insert(LaceUser user)
    {
        user.UserId = _nextId++;
        _users.Add(user);
        return Task.CompletedTask;
    }

    public Task<LaceUser?> Read(int id)
    {
        var user = _users.FirstOrDefault(u => u.UserId == id);
        return Task.FromResult(user);
    }

    public Task<int> CheckEmail(string email)
    {
        var count = _users.Count(u => u.Email == email);
        return Task.FromResult(count);
    }

    public Task<LoginResultDTO?> GetUserIDAndPasswordHash(string email)
    {
        var user = _users.FirstOrDefault(u => u.Email == email);
        if (user == null) return Task.FromResult<LoginResultDTO?>(null);
        return Task.FromResult<LoginResultDTO?>(new LoginResultDTO
        {
            UserId = user.UserId,
            PasswordHash = user.PasswordHash
        });
    }

    public Task Update(LaceUser user)
    {
        for (int i = 0; i < _users.Count; i++)
        {
            if (_users[i].UserId == user.UserId)
            {
                _users[i] = user;
                return Task.CompletedTask;
            }
        }
        return Task.CompletedTask;
    }

    public Task Delete(int id)
    {
        _users.RemoveAll(u => u.UserId == id);
        return Task.CompletedTask;
    }
}
