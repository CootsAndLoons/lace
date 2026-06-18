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
        [BindProperty]
        public TodoList TodoList { get; set; }
        [BindProperty]
        public CollectionItem CollectionItem { get; set; }
        [BindProperty]
        public LaceUser AppUser { get; set; }
        [BindProperty]
        public string? NewPassword { get; set; }

        public int UserId => int.Parse(HttpContext.User.FindFirst("id")!.Value);
        public List<TodoItem> TodoItems { get; set; }
        public List<TodoList> TodoLists { get; set; }
        public async Task OnGet()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            TodoLists = (await _todoListService.GetLists(UserId)).ToList();
            AppUser = await _userService.Read(UserId);
        }
        public async Task<IActionResult> OnPostCreateTask()
        {
            foreach (var key in ModelState.Keys.Where(k => !k.StartsWith("TodoItem")).ToList())
                ModelState.Remove(key);

            if (!ModelState.IsValid)
            {
                TodoLists = (await _todoListService.GetLists(UserId)).ToList();
                TodoItems = (await _todoItemServices.GetTasks(UserId)).ToList();
                return Page();
            }

            await _todoItemServices.Insert(TodoItem, UserId);

            return RedirectToPage();
        }
        public async Task<IActionResult> OnGetTasksForList(DateOnly date)
        {
            var items = await _todoItemServices.GetTasksForTaskList(UserId, date);
            return new JsonResult(items);
        }
        public async Task<IActionResult> OnPostCreateCollectionList()
        {
            foreach (var key in ModelState.Keys.Where(k => !k.StartsWith("TodoList")).ToList())
                ModelState.Remove(key);

            if (!ModelState.IsValid)
            {
                return Page();
            }
            TodoList.UserId = UserId;
            await _todoListService.Insert(TodoList);
            TodoLists = (await _todoListService.GetLists(UserId)).ToList();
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
            var items = await _todoListService.GetCollectionItems(listId);
            return new JsonResult(items);
        }

        public async Task<IActionResult> OnPostSettingsLogout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToPage("/Index");
        }

        public async Task<IActionResult> OnPostSettingsDelete()
        {
            await _userService.Delete(UserId);
            await HttpContext.SignOutAsync();
            return RedirectToPage("/Index");
        }

        public async Task<IActionResult> OnPostSettingsUpdate()
        {
            var existing = await _userService.Read(UserId);
            existing.Email = AppUser.Email;

            if (!string.IsNullOrWhiteSpace(NewPassword))
                existing.PasswordHash = LaceUser.HashPassword(NewPassword);

            await _userService.Update(existing);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleStatus(int todoTaskId)
        {
            var item = await _todoItemServices.GetTodoItem(todoTaskId);
            if (item == null || item.UserId != UserId)
                return new NotFoundResult();

            await _todoItemServices.ToggleStatus(item);
            return new OkResult();
        }

        public async Task<IActionResult> OnPostDeleteCollectionList(int listId)
        {
            await _todoListService.DeleteList(listId);
            return new OkResult();
        }

        public async Task<IActionResult> OnPostDeleteCollectionItem(int collectionItemId)
        {
            await _todoListService.DeleteCollectionItem(collectionItemId);
            return new OkResult();
        }

        public async Task<IActionResult> OnPostCreateCollectionItem()
        {
            foreach (var key in ModelState.Keys.Where(k => !k.StartsWith("CollectionItem")).ToList())
                ModelState.Remove(key);

            if (!ModelState.IsValid)
                return new BadRequestResult();

            await _todoListService.AddCollectionItem(CollectionItem);
            return new OkResult();
        }

        public async Task<IActionResult> OnPostApplyCollection(int listId, string date, string? startTime)
        {
            var parsedDate = DateOnly.Parse(date);
            TimeOnly? parsedStartTime = string.IsNullOrWhiteSpace(startTime) ? null : TimeOnly.Parse(startTime);

            await _todoListService.ApplyCollectionToDate(listId, parsedDate, parsedStartTime, UserId);
            return new OkResult();
        }
    }
}
