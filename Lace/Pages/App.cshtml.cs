using Lace.BLL;
using Lace.Domain.Todo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lace.Pages
{
    [Authorize]
    public class AppModel : PageModel
    {
        private readonly TodoItemServices _todoItemServices;
        public AppModel(TodoItemServices todoItemServices)
        {
            _todoItemServices = todoItemServices;
        }

        [BindProperty]
        public TodoItem TodoItem { get; set; }

        public List<TodoItem> TodoItems { get; set; }
        public async Task OnGet()
        {
            var items = await _todoItemServices.GetAll();
            TodoItems = items.ToList();
        }
        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            TodoItem.CreatedAt = DateTime.Now;
            await _todoItemServices.Insert(TodoItem);

            return RedirectToPage();
        }
    }
}
