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
}
