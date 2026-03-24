using Dapper;
using Lace.Models;
using Microsoft.Data.SqlClient;

namespace Lace.DAL;

public class TodoItemRepository
{
    private readonly string _connectionString;
    public TodoItemRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    public void Insert(TodoItem todoItem)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string cmd = "INSERT INTO Task (Title, Description, DueDate, Status, CreatedAt) VALUES (@Title, @Description, @DueDate, @Status, @CreatedAt)";
            connection.Execute(cmd, todoItem);
        }

    }
    public IEnumerable<TodoItem> GetAll()
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string cmd = "SELECT * FROM Task";
            return connection.Query<TodoItem>(cmd);
        }
    }
    public TodoItem? GetTodoItem(int id)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string cmd = "SELECT * FROM Task WHERE TaskID = @Id";
            return connection.QueryFirstOrDefault<TodoItem>(cmd, new { Id = id });
        }
    }

}
