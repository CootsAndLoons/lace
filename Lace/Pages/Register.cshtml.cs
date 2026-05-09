using Lace.BLL;
using Lace.Domain.Users;
using Lace.Domain.Todo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lace.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly UserService _userService;
        [BindProperty]
        public RegisterDTO UserRegister { get; set; }

        public RegisterModel(UserService userService)
        {
            _userService = userService;
        }
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPost()
        {
            if (!await _userService.CheckEmail(UserRegister.Email))
            {
                //add notifications, errors
                Console.WriteLine("----------------------");
                Console.WriteLine("This email is taken!");
                Console.WriteLine("----------------------");
                return Page();
            }
            await _userService.Insert(UserRegister);
            return RedirectToPage("/Index");
        }

    }
}
