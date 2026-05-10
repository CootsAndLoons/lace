using Dapper;
using Lace.BLL;
using Lace.Domain.Todo;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;

namespace Lace.DAL;

public class TodoItemRepository : ITodoItemRepository
{
    private readonly IDatabaseFactory _databaseFactory;
    public TodoItemRepository(IDatabaseFactory databaseFactory)
    {
        _databaseFactory = databaseFactory;
    }

    public async Task Insert(TodoItem todoItem)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "INSERT INTO TodoTask (Title, Description, DueDate, Status, CreatedAt, UserId) VALUES (@Title, @Description, @DueDate, @Status, @CreatedAt, @UserID)";
        await connection.ExecuteAsync(cmd, todoItem);
    }
    public async Task<IEnumerable<TodoItem>> GetTasks(int id)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT * FROM TodoTask WHERE UserID = @Id";
        return await connection.QueryAsync<TodoItem>(cmd, new { @Id = id });
    }
    public async Task<TodoItem?> GetTodoItem(int id)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT * FROM TodoTask WHERE TodoTaskID = @Id";
        return await connection.QueryFirstOrDefaultAsync<TodoItem>(cmd, new { Id = id });
    }
    public async Task DeleteItem(int id)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "DELETE FROM TodoTask WHERE TodoTaskID = @Id";
        await connection.ExecuteAsync(cmd, new { Id = id });
    }
    public async Task UpdateItem(TodoItem todoItem)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = $"UPDATE TodoTask SET Title = @Title, Description = @Description, DueDate = @DueDate, Status = @Status WHERE TodoTaskID = @Id";
        await connection.ExecuteAsync(cmd, new { Title = todoItem.Title, Description = todoItem.Description, DueDate = todoItem.DueDate, Status = todoItem.Status, Id = todoItem.TodoTaskID });

    }
}
