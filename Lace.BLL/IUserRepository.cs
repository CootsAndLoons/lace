using System;
using Lace.Domain.Users;

namespace Lace.BLL;

public interface IUserRepository
{
    public Task Insert(LaceUser user);
    public Task Delete(int id);
    public Task Update(LaceUser user);
    public Task<LaceUser?> Read(int id);
    public Task<int> CheckEmail(string email);
    public Task<LoginResultDTO?> GetUserIDAndPasswordHash(string email);
}
