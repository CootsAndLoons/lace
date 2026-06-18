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
        string cmd = "INSERT INTO TodoTask (Title, Description, DueDate, StartTime, DueTime, Status, CreatedAt, CompletedAt, UserId, TodoListId) VALUES (@Title, @Description, @DueDate, @StartTime, @DueTime, @Status, @CreatedAt, @CompletedAt, @UserId, @TodoListId)";
        await connection.ExecuteAsync(cmd, new { todoItem.Title, todoItem.Description, todoItem.DueDate, todoItem.StartTime, todoItem.DueTime, Status = todoItem.Status.ToString(), todoItem.CreatedAt, todoItem.CompletedAt, todoItem.UserId, todoItem.TodoListId });
    }
    public async Task<IEnumerable<TodoItem>> GetTasks(int id)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT * FROM TodoTask WHERE UserId = @Id";
        return await connection.QueryAsync<TodoItem>(cmd, new { @Id = id });
    }
    public async Task<TodoItem?> GetTodoItem(int id)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT * FROM TodoTask WHERE TodoTaskId = @Id";
        return await connection.QueryFirstOrDefaultAsync<TodoItem>(cmd, new { Id = id });
    }
    public async Task DeleteItem(int id)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "DELETE FROM TodoTask WHERE TodoTaskId = @Id";
        await connection.ExecuteAsync(cmd, new { Id = id });
    }
    public async Task UpdateItem(TodoItem todoItem)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "UPDATE TodoTask SET Title = @Title, Description = @Description, DueDate = @DueDate, StartTime = @StartTime, DueTime = @DueTime, Status = @Status, CompletedAt = @CompletedAt, TodoListId = @TodoListId WHERE TodoTaskId = @Id";
        await connection.ExecuteAsync(cmd, new { todoItem.Title, todoItem.Description, todoItem.DueDate, todoItem.StartTime, todoItem.DueTime, Status = todoItem.Status.ToString(), todoItem.CompletedAt, todoItem.TodoListId, Id = todoItem.TodoTaskId });

    }

    public async Task<IEnumerable<TodoItem>> GetTasksForDate(int userId, DateOnly date)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = @"SELECT * FROM TodoTask WHERE UserId = @Id AND TodoListId IS NULL AND (
            DueDate = @Date
            OR (DueDate < @Date AND Status IN ('Pending', 'PastDue'))
            OR (DueDate IS NULL AND Status = 'Pending')
            OR (DueDate IS NULL AND Status = 'Completed' AND CompletedAt = @Date)
        )";
        return await connection.QueryAsync<TodoItem>(cmd, new { Id = userId, Date = date });
    }
}
