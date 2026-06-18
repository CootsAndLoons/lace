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
    public async Task Insert(LaceUser user)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "INSERT INTO [User] (Email, PasswordHash) VALUES (@Email, @PasswordHash)";

        await connection.ExecuteAsync(cmd, new
        {
            user.Email,
            user.PasswordHash,
        });
    }
    public async Task Delete(int id)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "DELETE FROM [User] WHERE UserId = @Id";

        await connection.ExecuteAsync(cmd, new { Id = id });
    }
    public async Task Update(LaceUser user)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "UPDATE [User] SET Email = @Email, PasswordHash = @PasswordHash WHERE UserId = @UserId";

        await connection.ExecuteAsync(cmd, new
        {
            user.Email,
            user.PasswordHash,
            user.UserId,
        });
    }
    public async Task<LaceUser?> Read(int id)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT UserId, Email, PasswordHash FROM [User] WHERE UserId = @Id";
        return await connection.QueryFirstOrDefaultAsync<LaceUser>(cmd, new { Id = id });
    }
    public async Task<int> CheckEmail(string email)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT COUNT(Email) FROM [User] WHERE Email = @Email";
        int count = await connection.QueryFirstAsync<int>(cmd, new { Email = email });
        return count;
    }
    public async Task<LoginResultDTO?> GetUserIDAndPasswordHash(string email)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT UserId, PasswordHash FROM [User] WHERE Email = @Email";
        return await connection.QueryFirstOrDefaultAsync<LoginResultDTO?>(cmd, new { Email = email });
    }
}
