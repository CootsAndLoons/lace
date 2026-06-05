using System.Security.Claims;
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
        private readonly TodoListService _todoListService;
        public AppModel(TodoItemServices todoItemServices, TodoListService todoListService)
        {
            _todoItemServices = todoItemServices;
            _todoListService = todoListService;
        }

        [BindProperty]
        public TodoItem TodoItem { get; set; }
        public int UserID => int.Parse(HttpContext.User.FindFirst("id")!.Value);
        public List<TodoItem> TodoItems { get; set; }
        public List<TodoList> TodoLists { get; set; }
        public async Task OnGet()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            TodoItems = (await _todoItemServices.GetTasksForTaskList(UserID, today)).ToList();
            TodoLists = (await _todoListService.GetLists(UserID)).ToList();
        }
        public async Task<IActionResult> OnPostCreateTask()
        {
            if (!ModelState.IsValid)
            {
                TodoLists = (await _todoListService.GetLists(UserID)).ToList();
                TodoItems = (await _todoItemServices.GetTasks(UserID)).ToList();
                return Page();
            }

            TodoItem.CreatedAt = DateTime.Now;
            TodoItem.UserID = UserID;
            await _todoItemServices.Insert(TodoItem);

            return RedirectToPage();
        }
        public async Task<IActionResult> OnGetTasksForList(DateOnly date)
        {
            var items = await _todoItemServices.GetTasksForTaskList(UserID, date);
            return new JsonResult(items);
        }
    }
}
