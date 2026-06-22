using Lace.BLL;
using Lace.Domain.Todo;

public class FakeTodoListRepo : ITodoListRepository
{
    private List<TodoList> _lists = new();
    private int _nextId = 1;

    public Task<int> Insert(TodoList todoList)
    {
        todoList.TodoListId = _nextId++;
        _lists.Add(todoList);
        return Task.FromResult(todoList.TodoListId);
    }

    public Task<IEnumerable<TodoList>> GetAllLists(int UserId)
    {
        var result = _lists.Where(l => l.UserId == UserId);
        return Task.FromResult(result);
    }

    public Task Rename(int ListId, string newName)
    {
        var list = _lists.FirstOrDefault(l => l.TodoListId == ListId);
        if (list != null) list.Name = newName;
        return Task.CompletedTask;
    }

    public Task<int> CheckName(string name)
    {
        var count = _lists.Count(l => l.Name == name);
        return Task.FromResult(count);
    }

    public Task<IEnumerable<TodoItem>> GetItemsFromList(int ListId)
    {
        return Task.FromResult(Enumerable.Empty<TodoItem>());
    }

    public Task Delete(int listId)
    {
        _lists.RemoveAll(l => l.TodoListId == listId);
        return Task.CompletedTask;
    }
}
