using System.Security.Claims;
using Lace.BLL;
using Lace.Domain.Todo;
using Lace.Domain.Users;
using Microsoft.AspNetCore.Authentication;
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
        private readonly UserService _userService;
        public AppModel(TodoItemServices todoItemServices, TodoListService todoListService, UserService userService)
        {
            _todoItemServices = todoItemServices;
            _todoListService = todoListService;
            _userService = userService;
        }

        [BindProperty]
        public TodoItem TodoItem { get; set; }
        public int UserID => int.Parse(HttpContext.User.FindFirst("id")!.Value);
        public List<TodoItem> TodoItems { get; set; }
        public List<TodoList> TodoLists { get; set; }
        [BindProperty]
        public TodoList TodoList { get; set; }
        [BindProperty]
        public ExtendedUser AppUser { get; set; }
        public async Task OnGet()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            TodoItems = (await _todoItemServices.GetTasksForTaskList(UserID, today)).ToList();
            TodoLists = (await _todoListService.GetLists(UserID)).ToList();
            AppUser = await _userService.Read(UserID);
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
        public async Task<IActionResult> OnPostCreateCollectionList()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            TodoList.UserId = UserID;
            await _todoListService.Insert(TodoList);
            TodoLists = (await _todoListService.GetLists(UserID)).ToList();
            return Page();
        }
        public async Task<IActionResult> OnPostRenameCollectionList()
        {
            if (await _todoListService.Rename(TodoList.TodoListId, TodoList.Name))
            {
                return new OkResult();
            }
            return new BadRequestResult();
        }
        public async Task<IActionResult> OnGetCollectionListItems(int listId)
        {
            var items = await _todoListService.GetItemsFromList(listId);
            return new JsonResult(items);
        }

        public async Task<IActionResult> OnPostSettingsLogout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToPage("/Index");
        }

        public async Task<IActionResult> OnPostSettingsDelete()
        {
            await _userService.Delete(UserID);
            await HttpContext.SignOutAsync();
            return RedirectToPage("/Index");
        }

        public async Task<IActionResult> OnPostSettingsUpdate()
        {
            await _userService.Update(AppUser);
            return RedirectToPage();
        }
    }
}
