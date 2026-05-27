using System;
using Lace.Domain.Users;

namespace Lace.Domain.Todo;

public class TodoList
{
    public int TodoListId { get; set; }
    public string Name { get; set; }
    public int UserId { get; set; }
}
