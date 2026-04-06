using Dapper;
using Lace.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;

namespace Lace.DAL;

public class TodoItemRepository
{
    public readonly IConfiguration _connectionString;
    public TodoItemRepository(IConfiguration configuration)
    {
        _connectionString = configuration;
    }
    public SqlConnection GetConnection()
    {
        return new SqlConnection(_connectionString.GetConnectionString("DefaultConnection"));
    }
    public async void Insert(TodoItem todoItem)
    {
        using var connection = GetConnection();
        string cmd = "INSERT INTO TodoTask (Title, Description, DueDate, Status, CreatedAt) VALUES (@Title, @Description, @DueDate, @Status, @CreatedAt)";
        connection.Execute(cmd, todoItem);
    }
    public IEnumerable<TodoItem> GetAll()
    {
        using var connection = GetConnection();
        string cmd = "SELECT * FROM TodoTask";
        return connection.Query<TodoItem>(cmd);
    }
    public TodoItem? GetTodoItem(int id)
    {
        using var connection = GetConnection();
        string cmd = "SELECT * FROM TodoTask WHERE TodoTaskID = @Id";
        return connection.QueryFirstOrDefault<TodoItem>(cmd, new { Id = id });
    }
    public void DeleteItem(int id)
    {
        using var connection = GetConnection();
        string cmd = "DELETE FROM TodoTask WHERE TodoTaskID = @Id";
        connection.Execute(cmd, new { Id = id });
    }
    public void UpdateItem(TodoItem todoItem)
    {
        using var connection = GetConnection();
        string cmd = $"UPDATE TodoTask SET Title = @Title, Description = @Description, DueDate = @DueDate, Status = @Status WHERE TodoTaskID = @Id";
        connection.Execute(cmd, new { Title = todoItem.Title, Description = todoItem.Description, DueDate = todoItem.DueDate, Status = todoItem.Status, Id = todoItem.TodoTaskID });

    }
    public IEnumerable<TodoItem> GetAllTest()
    {
        using var connection = GetConnection();
        string cmd = "SELECT * FROM TodoTask";
        return connection.Query<TodoItem>(cmd);
    }
}
