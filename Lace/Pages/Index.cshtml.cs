using Lace.BAL;
using Lace.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lace.Pages;

public class IndexModel : PageModel
{
    private readonly TodoItemServices _todoItemServices;
    public IndexModel(TodoItemServices todoItemServices)
    {
        _todoItemServices = todoItemServices;
    }

    [BindProperty]
    public TodoItem TodoItem { get; set; }
    public void OnGet()
    {

    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        TodoItem.CreatedAt = DateTime.Now;
        _todoItemServices.Insert(TodoItem);

        System.Console.WriteLine("NICE!");
        return RedirectToPage();
    }
}
