using Lace.BLL;
using Lace.Domain.Todo;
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

        public async Task OnGet(int id)
        {
            TodoItem = await _todoItemServices.GetTodoItem(id);
        }

        public async Task<IActionResult> OnPostDelete(int id)
        {
            await _todoItemServices.Delete(id);
            return RedirectToPage("/Index");
        }

        public async Task<IActionResult> OnPostEdit(TodoItem todoItem, int id)
        {
            todoItem.TodoTaskID = id;
            await _todoItemServices.Update(todoItem);
            return RedirectToPage("/Index");
        }
    }
}
