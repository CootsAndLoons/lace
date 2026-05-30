using Lace.Domain.Todo;
using Lace.Domain.Users;

public class TodoListService
{
    private readonly ITodoListRepository _todoListRepository;
    public TodoListService(ITodoListRepository todoListRepository)
    {
        _todoListRepository = todoListRepository;
    }

    public async Task Insert(TodoList todoList)
    {
        await _todoListRepository.Insert(todoList);
    }
    public async Task<IEnumerable<TodoList>> GetLists(int UserId)
    {
        return await _todoListRepository.GetAllLists(UserId);
    }

    public async Task<bool> Rename(int ListId, string newName)
    {
        if (await _todoListRepository.CheckName(newName) > 0)
        {
            return false;
        }

        await _todoListRepository.Rename(ListId, newName);
        return true;
    }

    public async Task<IEnumerable<TodoItem>> GetItemsFromList(int ListId)
    {
        return await _todoListRepository.GetItemsFromList(ListId);
    }

}