using Lace.Domain.Todo;

public interface ITodoListRepository
{
    public Task<int> Insert(TodoList todoList);
    public Task<IEnumerable<TodoList>> GetAllLists(int UserId);
    public Task Rename(int ListId, string newName);
    public Task<int> CheckName(string name);
    public Task<IEnumerable<TodoItem>> GetItemsFromList(int ListId);
    public Task Delete(int listId);
}