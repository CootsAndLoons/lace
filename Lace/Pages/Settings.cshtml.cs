using Lace.BLL;
using Lace.DAL;
using Lace.Domain.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lace.Pages
{
    [Authorize]
    public class SettingsModel : PageModel
    {
        private readonly UserService _userService;
        public SettingsModel(UserService userService)
        {
            _userService = userService;
        }
        [BindProperty]
        public required ExtendedUser AppUser { get; set; }
        private int UserID
        {
            get
            {
                return int.Parse(HttpContext.User.FindFirst("id")!.Value);
            }
        }
        public async Task OnGet()
        {
            AppUser = await _userService.Read(UserID);
        }

        public async Task<IActionResult> OnPostLogout()
        {
            return await LogoutAndRedirect();
        }

        public async Task<IActionResult> OnPostDelete()
        {
            await _userService.Delete(UserID);
            return await LogoutAndRedirect();
        }
        public async Task<IActionResult> OnPostUpdate()
        {
            await _userService.Update(AppUser);
            return RedirectToPage("/Index");
        }
        public async Task<IActionResult> LogoutAndRedirect()
        {
            await HttpContext.SignOutAsync();
            return RedirectToPage("/Index");
        }
    }
}
