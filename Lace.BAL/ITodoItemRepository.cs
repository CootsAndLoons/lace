using System;
using Lace.Models;

namespace Lace.BAL;

public interface ITodoItemRepository
{
    public Task Insert(TodoItem todoItem);
    public Task<IEnumerable<TodoItem>> GetAll();
    public Task<TodoItem?> GetTodoItem(int id);
    public Task DeleteItem(int id);
    public Task UpdateItem(TodoItem todoItem);
}
