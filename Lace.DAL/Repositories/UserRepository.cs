using System;
using Dapper;
using Lace.BLL;
using Lace.Domain.Users;

namespace Lace.DAL;

public class UserRepository : IUserRepository
{
    private readonly IDatabaseFactory _databaseFactory;
    public UserRepository(IDatabaseFactory databaseFactory)
    {
        _databaseFactory = databaseFactory;
    }
    public async Task Insert(User user)
    {
        var extendedUser = user as ExtendedUser;

        using var connection = _databaseFactory.GetConnection();
        string cmd = "INSERT INTO UserTable (Email, PasswordHash, DateOfBirth, Location, Occupation, CommunicationPreference) VALUES (@Email, @PasswordHash, @DateOfBirth, @Location, @Occupation, @CommunicationPreference)";

        await connection.ExecuteAsync(cmd, new
        {
            user.Email,
            user.PasswordHash,
            DateOfBirth = extendedUser?.DateOfBirth?.ToDateTime(TimeOnly.MinValue),
            extendedUser?.Location,
            extendedUser?.Occupation,
            CommunicationPreference = extendedUser?.ComPreference.ToString()
        });
    }
}
