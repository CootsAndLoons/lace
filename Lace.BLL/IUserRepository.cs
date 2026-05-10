using System;
using Lace.Domain.Users;

namespace Lace.BLL;

public interface IUserRepository
{
    public Task Insert(User user);
    public Task Delete(int id);
    public Task Update(ExtendedUser user);
    public Task<ExtendedUser?> Read(int id);
    public Task<int> CheckEmail(string email);
    public Task<LoginResultDTO?> GetUserIDAndPasswordHash(string email);
}
