# Database Connection Factory Pattern - Explanation

## The Problem with Injecting IConfiguration Directly

Looking at the original `TodoItemRepository.cs`, injecting `IConfiguration` directly has several issues:

1. **Repository knows too much**: Your data access layer shouldn't need to know about configuration infrastructure
2. **Testing is harder**: You have to mock `IConfiguration` just to test your repository
3. **Tight coupling**: Your repository is coupled to the configuration system
4. **Inconsistent code**: Different methods create connections differently, leading to bugs

## What "Isolated Class" Means

An **isolated class** is a separate class with a single responsibility. In this case, it's a class whose only job is creating database connections. This follows the **Factory Pattern**.

### Example: DbConnectionFactory.cs

```csharp
public class DbConnectionFactory
{
    private readonly string _connectionString;
    
    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }
    
    public SqlConnection GetConnection()
    {
        return new SqlConnection(_connectionString);
    }
}
```

### Updated TodoItemRepository.cs

```csharp
public class TodoItemRepository
{
    private readonly DbConnectionFactory _connectionFactory;
    
    public TodoItemRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    
    public IEnumerable<TodoItem> GetAll()
    {
        using var connection = _connectionFactory.GetConnection();
        string cmd = "SELECT * FROM TodoTask";
        return connection.Query<TodoItem>(cmd);
    }
    
    public async Task Insert(TodoItem todoItem)
    {
        using var connection = _connectionFactory.GetConnection();
        string cmd = "INSERT INTO TodoTask (Title, Description, DueDate, Status, CreatedAt) VALUES (@Title, @Description, @DueDate, @Status, @CreatedAt)";
        await connection.ExecuteAsync(cmd, todoItem);
    }
}
```

## Why This Is Better

1. **Single Responsibility**: The factory only creates connections; the repository only does data access
2. **Easier testing**: Mock `DbConnectionFactory` instead of `IConfiguration`
3. **Reusable**: Multiple repositories can share the same connection factory
4. **Consistent**: All repositories get connections the same way
5. **Decoupled**: Repository doesn't know about configuration infrastructure

## Connection Lifecycle: Opening and Closing Per Request

### How It Works

Yes, with the `using` statement, each operation:
1. **Opens** the connection when you call a method (like `Execute()` or `Query()`)
2. **Closes** it immediately when the `using` block ends

```csharp
public async Task Insert(TodoItem todoItem)
{
    using var connection = GetConnection(); // Connection created
    await connection.ExecuteAsync(cmd, todoItem); // Opens, executes, closes
} // using block ends, connection disposed
```

### Is This Good or Bad?

**This is GOOD for most applications** because:

✓ **Prevents connection leaks**: Connections are always released back to the pool  
✓ **Connection pooling**: ADO.NET automatically pools connections, so "opening" a connection just gets one from the pool (very fast)  
✓ **Scalability**: Doesn't hold connections longer than needed  
✓ **Simplicity**: Don't have to manage connection lifetime manually

### When You'd Want a Different Approach

You'd want to reuse a connection across multiple operations if:
- You need **transactions** across multiple operations
- You're doing **multiple operations in sequence** and want to reuse the same connection
- You have **very high-frequency operations** where even pool overhead matters

### Connection Pooling Explained

ADO.NET automatically pools connections. When you "close" a connection:
- The connection isn't actually destroyed
- It's returned to a pool
- When you "open" a new connection with the same connection string, you get one from the pool
- This makes connection-per-operation very efficient

## Example: Using Transactions (When You Need One Connection)

If you need to perform multiple operations atomically:

```csharp
public async Task InsertMultipleItems(List<TodoItem> items)
{
    using var connection = _connectionFactory.GetConnection();
    connection.Open();
    
    using var transaction = connection.BeginTransaction();
    try
    {
        foreach (var item in items)
        {
            string cmd = "INSERT INTO TodoTask (Title, Description, DueDate, Status, CreatedAt) VALUES (@Title, @Description, @DueDate, @Status, @CreatedAt)";
            await connection.ExecuteAsync(cmd, item, transaction);
        }
        
        transaction.Commit();
    }
    catch
    {
        transaction.Rollback();
        throw;
    }
}
```

## Conclusion

Your senior engineer is correct. The isolated factory class pattern is:
- Cleaner
- More maintainable
- Follows SOLID principles
- Standard practice in production applications

For a typical CRUD application, the connection-per-operation pattern (using `using` statements) is the recommended approach.
