using Lace.Domain.Todo;

namespace Lace.BLL;

public class TodoItemServices
{

    private readonly ITodoItemRepository _todoRepo;

    public TodoItemServices(ITodoItemRepository todoItemRepository)
    {
        _todoRepo = todoItemRepository;
    }

    public async Task Insert(TodoItem todoItem, int userId)
    {
        todoItem.CreatedAt = DateTime.Now;
        todoItem.UserId = userId;
        todoItem.Status = Status.Pending;
        await _todoRepo.Insert(todoItem);
    }

    public async Task<IEnumerable<TodoItem>> GetTasks(int id)
    {
        return await _todoRepo.GetTasks(id);
    }

    public async Task<TodoItem?> GetTodoItem(int id)
    {
        return await _todoRepo.GetTodoItem(id);
    }

    public async Task Delete(int id)
    {
        await _todoRepo.DeleteItem(id);
    }

    public async Task Update(TodoItem todoItem)
    {
        await _todoRepo.UpdateItem(todoItem);
    }

    public async Task<IEnumerable<TodoItem>> GetTasksForTaskList(int userId, DateOnly date)
    {
        var itemsNoDate = await _todoRepo.GetTaskWithoutDate(userId);
        var itemsWithDate = await _todoRepo.GetTaskByDate(userId, date);

        return itemsWithDate.Concat(itemsNoDate);
    }
}
