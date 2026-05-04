using Lace.BLL;
using Lace.DAL;
using Lace.Domain.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lace.Pages
{
    public class SettingsModel : PageModel
    {
        private readonly UserService _userService;
        public SettingsModel(UserService userService)
        {
            _userService = userService;
        }
        [BindProperty]
        public ExtendedUser AppUser { get; set; }
        public async Task OnGet()
        {
            var userId = HttpContext.User.FindFirst("id")?.Value;
            AppUser = await _userService.Read(int.Parse(userId));
        }
    }
}
