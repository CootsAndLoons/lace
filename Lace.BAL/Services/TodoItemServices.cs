using Dapper;
using Lace.DAL;
using Lace.Models;

namespace Lace.BAL;

public class TodoItemServices
{

    private readonly TodoItemRepository _todoRepo;

    public TodoItemServices(TodoItemRepository todoItemRepository)
    {
        _todoRepo = todoItemRepository;
    }

    public void Insert(TodoItem todoItem)
    {
        _todoRepo.Insert(todoItem);
    }

    public IEnumerable<TodoItem> GetAll()
    {
        return _todoRepo.GetAll();
    }

    public TodoItem? GetTodoItem(int id)
    {
        return _todoRepo.GetTodoItem(id);
    }

    public void Delete(int id)
    {
        _todoRepo.DeleteItem(id);
    }

    public void Update(TodoItem todoItem)
    {
        _todoRepo.UpdateItem(todoItem);
    }


}
