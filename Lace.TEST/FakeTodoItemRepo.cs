using Lace.BLL;
using Lace.Domain.Todo;

public class FakeTodoItemRepo : ITodoItemRepository
{
    private List<TodoItem> _todoItems = new();
    public Task DeleteItem(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<TodoItem>> GetTaskByDate(int userId, DateOnly date)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<TodoItem>> GetTasks(int id)
    {
        List<TodoItem> returnItems = new();
        foreach (var item in _todoItems)
        {
            if (item.UserID == id)
            {
                returnItems.Add(item);
            }
        }
        return Task.FromResult(returnItems.AsEnumerable());
    }

    public Task<IEnumerable<TodoItem>> GetTaskWithoutDate(int userId)
    {
        throw new NotImplementedException();
    }

    public Task<TodoItem?> GetTodoItem(int id)
    {
        TodoItem? found = null;
        foreach (var item in _todoItems)
        {
            if (item.TodoTaskID == id)
            {
                found = item;
                break;
            }
        }
        return Task.FromResult(found);
    }

    public Task Insert(TodoItem todoItem)
    {
        _todoItems.Add(todoItem);
        return Task.CompletedTask;
    }

    public Task UpdateItem(TodoItem todoItem)
    {
        for (int i = 0; i < _todoItems.Count; i++)
        {
            if (_todoItems[i].TodoTaskID == todoItem.TodoTaskID)
            {
                _todoItems[i] = todoItem;
                return Task.CompletedTask;
            }
        }
        return Task.CompletedTask;
    }
}