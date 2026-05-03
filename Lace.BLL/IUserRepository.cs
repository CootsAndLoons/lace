using System;
using Lace.Domain.Users;

namespace Lace.BLL;

public interface IUserRepository
{
    public Task Insert(User user);
}
