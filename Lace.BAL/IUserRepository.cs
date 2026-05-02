using System;
using Lace.Model.Users;

namespace Lace.BAL;

public interface IUserRepository
{
    public Task Insert(User user);
}
