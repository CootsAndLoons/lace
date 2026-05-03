using System.Security.Claims;
using Lace.Domain.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lace.Pages
{
    public class LoginModel : PageModel
    {
        public LoginModel()
        {

        }
        [BindProperty]
        public LoginDTO UserLogin { get; set; }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();


            List<Claim> claims = new();
            claims.Add(new Claim(ClaimTypes.Email, UserLogin.Email));
            claims.Add(new Claim("id", "1"));

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(claimsIdentity));

            return RedirectToPage("/Index");
        }
    }
}
