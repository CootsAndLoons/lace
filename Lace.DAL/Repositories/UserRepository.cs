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
    public async Task Delete(int id)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "DELETE FROM UserTable WHERE UserID = @Id";

        await connection.ExecuteAsync(cmd, new { Id = id });
    }
    public async Task Update(ExtendedUser user)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "UPDATE UserTable SET Email = @Email, DateOfBirth = @DateOfBirth, Location = @Location, Occupation = @Occupation, CommunicationPreference = @CommunicationPreference";

        await connection.ExecuteAsync(cmd, new
        {
            Email = user.Email,
            DateOfBirth = user.DateOfBirth,
            Location = user.Location,
            Occupation = user.Occupation,
            CommunicationPreference = user.ComPreference
        });
    }
    public async Task<ExtendedUser?> Read(int id)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT * FROM UserTable WHERE UserID = @Id";
        return await connection.QueryFirstOrDefaultAsync<ExtendedUser>(cmd, new { Id = id });
    }
    public async Task<int> CheckEmail(string email)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT COUNT(Email) FROM UserTable WHERE Email = @Email";
        int count = await connection.QueryFirstAsync<int>(cmd, new { Email = email });
        return count;
    }
    public async Task<LoginResultDTO?> GetUserIDAndPasswordHash(string email)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT UserID, PasswordHash FROM UserTable WHERE Email = @Email";
        return await connection.QueryFirstOrDefaultAsync<LoginResultDTO?>(cmd, new { @Email = email });
    }
}
