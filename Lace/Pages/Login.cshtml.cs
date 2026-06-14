using System.Security.Claims;
using Lace.BLL;
using Lace.Domain.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lace.Pages
{
    public class LoginModel : PageModel
    {
        private readonly UserService _userService;
        public LoginModel(UserService userService)
        {
            _userService = userService;
        }
        [BindProperty]
        public required LoginDTO UserLogin { get; set; }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            string? userId = await _userService.CheckLoginCredentials(UserLogin);
            if (userId is null)
            {
                TempData["ToastMessage"] = "Wrong credentials";
                return Page();
            }

            List<Claim> claims = new();
            claims.Add(new Claim(ClaimTypes.Email, UserLogin.Email));
            claims.Add(new Claim("id", userId));

            var claimsidentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(claimsidentity));

            TempData["ToastMessage"] = "Logged in";
            return RedirectToPage("/App");
        }
    }
}
