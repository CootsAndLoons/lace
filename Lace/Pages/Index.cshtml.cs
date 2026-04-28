using Lace.BAL;
using Lace.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lace.Pages;

[Authorize]
public class IndexModel : PageModel
{
    private readonly TodoItemServices _todoItemServices;
    public IndexModel(TodoItemServices todoItemServices)
    {
        _todoItemServices = todoItemServices;
    }

    [BindProperty]
    public TodoItem TodoItem { get; set; }

    public List<TodoItem> TodoItems { get; set; }
    public void OnGet()
    {
        TodoItems = _todoItemServices.GetAll().ToList();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        TodoItem.CreatedAt = DateTime.Now;
        _todoItemServices.Insert(TodoItem);

        return RedirectToPage();
    }
}
