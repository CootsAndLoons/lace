using System;
using Lace.Domain.Todo;

namespace Lace.BLL;

public interface ITodoItemRepository
{
    public Task Insert(TodoItem todoItem);
    public Task<IEnumerable<TodoItem>> GetAll();
    public Task<TodoItem?> GetTodoItem(int id);
    public Task DeleteItem(int id);
    public Task UpdateItem(TodoItem todoItem);
}
