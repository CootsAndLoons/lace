using Dapper;
using Lace.BLL;
using Lace.Domain.Todo;

namespace Lace.DAL;

public class CollectionItemRepository : ICollectionItemRepository
{
    private readonly IDatabaseFactory _databaseFactory;

    public CollectionItemRepository(IDatabaseFactory databaseFactory)
    {
        _databaseFactory = databaseFactory;
    }

    public async Task Insert(CollectionItem item)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "INSERT INTO CollectionItem (Title, Description, Duration, TodoListId) VALUES (@Title, @Description, @Duration, @TodoListId)";
        await connection.ExecuteAsync(cmd, new
        {
            item.Title,
            item.Description,
            item.Duration,
            item.TodoListId,
        });
    }

    public async Task<IEnumerable<CollectionItem>> GetItems(int todoListId)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "SELECT * FROM CollectionItem WHERE TodoListId = @TodoListId";
        return await connection.QueryAsync<CollectionItem>(cmd, new { TodoListId = todoListId });
    }

    public async Task Delete(int collectionItemId)
    {
        using var connection = _databaseFactory.GetConnection();
        string cmd = "DELETE FROM CollectionItem WHERE CollectionItemId = @Id";
        await connection.ExecuteAsync(cmd, new { Id = collectionItemId });
    }
}
