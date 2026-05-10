using Lace.BLL;
using Lace.Domain.Todo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lace.Pages;

public class IndexModel : PageModel
{
    public List<TodoItem> TodoItems { get; set; }
    public async Task OnGet()
    {
    }
}
