using Lace.BAL;
using Lace.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lace
{
    public class DetailModel : PageModel
    {
        private readonly TodoItemServices _todoItemServices;

        public DetailModel(TodoItemServices todoItemServices)
        {
            _todoItemServices = todoItemServices;
        }

        public TodoItem TodoItem { get; set; }

        public void OnGet(int id)
        {
            TodoItem = _todoItemServices.GetTodoItem(id);
        }

        public IActionResult OnPostDelete(int id)
        {
            _todoItemServices.Delete(id);
            return RedirectToPage("/Index");
        }

        public IActionResult OnPostEdit(TodoItem todoItem, int id)
        {
            todoItem.TodoTaskID = id;
            _todoItemServices.Update(todoItem);
            return RedirectToPage("/Index");
        }
    }
}
