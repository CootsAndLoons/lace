using Lace.Domain.Todo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Namespace
{
    [Authorize]
    public class CollectionsModel : PageModel
    {
        private readonly TodoListService _todoListService;
        public CollectionsModel(TodoListService todoListService)
        {
            _todoListService = todoListService;
        }
        [BindProperty]
        public TodoList TodoList { get; set; }
        public List<TodoList> TodoLists { get; set; }
        public int UserID => int.Parse(HttpContext.User.FindFirst("id")!.Value);
        public async Task OnGetAsync()
        {
            var lists = await _todoListService.GetLists(UserID);
            TodoLists = lists.ToList();
        }
        public async Task<IActionResult> OnPostCreateList()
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
        public async Task<IActionResult> OnPostRename()
        {
            if (await _todoListService.Rename(TodoList.TodoListId, TodoList.Name))
            {
                return new OkResult();
            }
            return new BadRequestResult();
        }
        public async Task<IActionResult> OnGetItemsFromList(int listId)
        {
            var items = await _todoListService.GetItemsFromList(listId);
            return new JsonResult(items);
        }
    }
}
