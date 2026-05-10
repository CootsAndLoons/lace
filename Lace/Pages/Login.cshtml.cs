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

            string userID = await _userService.CheckLoginCredentials(UserLogin.Email, UserLogin.Password);
            if (userID == "0")
            {
                Console.WriteLine("wrong credentials");
                //handle with alerts
                return Page();
            }

            List<Claim> claims = new();
            claims.Add(new Claim(ClaimTypes.Email, UserLogin.Email));
            claims.Add(new Claim("id", userID));

            var claimsidentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(claimsidentity));

            return RedirectToPage("/Index");
        }
    }
}
