using System;
using Lace.Model.Users;

namespace Lace.Model.Todo;

public class TodoList
{
    public int ListID { get; set; }
    public string Name { get; set; }
    public User User { get; set; }
}
