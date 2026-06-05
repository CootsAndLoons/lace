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
        string cmd = "INSERT INTO TodoTask (Title, Description, DueDate, DueTime, IsAllDay, Status, CreatedAt, UserID, TodoListId) VALUES (@Title, @Description, @DueDate, @DueTime, @IsAllDay, @Status, @CreatedAt, @UserID, @TodoListId)";
        await connection.ExecuteAsync(cmd, new { todoItem.Title, todoItem.Description, todoItem.DueDate, todoItem.DueTime, todoItem.IsAllDay, Status = todoItem.Status.ToString(), todoItem.CreatedAt, todoItem.UserID, todoItem.TodoListId });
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
        string cmd = "UPDATE TodoTask SET Title = @Title, Description = @Description, DueDate = @DueDate, DueTime = @DueTime, IsAllDay = @IsAllDay, Status = @Status, TodoListId = @TodoListId WHERE TodoTaskID = @Id";
        await connection.ExecuteAsync(cmd, new { todoItem.Title, todoItem.Description, todoItem.DueDate, todoItem.DueTime, todoItem.IsAllDay, Status = todoItem.Status.ToString(), todoItem.TodoListId, Id = todoItem.TodoTaskID });

    }

    public async Task<IEnumerable<TodoItem>> GetTaskWithoutDate(int userId)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT * FROM TodoTask WHERE DueDate IS NULL AND UserID = @Id";
        return await connection.QueryAsync<TodoItem>(cmd, new { Id = userId });

    }

    public async Task<IEnumerable<TodoItem>> GetTaskByDate(int userId, DateOnly date)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT * FROM TodoTask WHERE UserID = @Id AND DueDate = @Date";
        return await connection.QueryAsync<TodoItem>(cmd, new { Id = userId, Date = date });
    }
}
