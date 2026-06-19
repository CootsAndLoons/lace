using Dapper;
using Lace.BLL;
using Lace.DAL;
using Lace.Domain.Todo;

public class TodoListRepository : ITodoListRepository
{
    private readonly IDatabaseFactory _databaseFactory;
    public TodoListRepository(IDatabaseFactory databaseFactory)
    {
        _databaseFactory = databaseFactory;
    }
    public async Task<int> Insert(TodoList todoList)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "INSERT INTO TodoList (Name, UserId) VALUES (@Name, @UserId); SELECT CAST(SCOPE_IDENTITY() AS INT);";

        return await connection.QuerySingleAsync<int>(cmd, new { todoList.Name, todoList.UserId });
    }
    public async Task<IEnumerable<TodoList>> GetAllLists(int UserId)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT * FROM TodoList WHERE UserId=@UserId";
        var userLists = await connection.QueryAsync<TodoList>(cmd, new { UserId });
        return userLists;

    }

    public async Task Rename(int ListId, string newName)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "UPDATE TodoList SET Name=@Name WHERE TodoListId = @Id";
        await connection.ExecuteAsync(cmd, new { Name = newName, Id = ListId });
    }

    public async Task<int> CheckName(string name)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT COUNT(Name) FROM TodoList WHERE Name=@Name";
        return await connection.QueryFirstAsync<int>(cmd, new { Name = name });
    }

    public async Task<IEnumerable<TodoItem>> GetItemsFromList(int ListId)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT * FROM TodoTask WHERE TodoListId = @ListId";
        return await connection.QueryAsync<TodoItem>(cmd, new { ListId = ListId });
    }

    public async Task Delete(int listId)
    {
        using var connection = _databaseFactory.GetConnection();
        await connection.ExecuteAsync("DELETE FROM CollectionItem WHERE TodoListId = @Id", new { Id = listId });
        await connection.ExecuteAsync("DELETE FROM TodoList WHERE TodoListId = @Id", new { Id = listId });
    }
}