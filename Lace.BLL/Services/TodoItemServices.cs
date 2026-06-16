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

    public async Task ToggleStatus(TodoItem item)
    {
        if (item.Status == Status.Completed)
        {
            item.Status = Status.Pending;
            item.CompletedAt = null;
        }
        else
        {
            item.Status = Status.Completed;
            item.CompletedAt = DateOnly.FromDateTime(DateTime.Now);
        }
        await _todoRepo.UpdateItem(item);
    }

    public async Task<IEnumerable<TodoItem>> GetTasksForTaskList(int userId, DateOnly date)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        var items = (await _todoRepo.GetTasksForDate(userId, date)).ToList();

        foreach (var item in items)
        {
            if (item.DueDate < date && item.Status == Status.Pending)
            {
                item.Status = Status.PastDue;
                await _todoRepo.UpdateItem(item);
            }
            else if (item.DueDate == date && item.Status != Status.Completed)
            {
                item.Status = Status.Pending;
                await _todoRepo.UpdateItem(item);
            }
        }
        return items;
    }
}
