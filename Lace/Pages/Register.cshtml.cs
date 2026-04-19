using Lace.BAL;
using Lace.Model.Users;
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
            Console.WriteLine("-------------------------------------");
            Console.WriteLine(UserRegister.isExtended);
            Console.WriteLine("-------------------------------------");
            await _userService.Insert(UserRegister);
            return RedirectToPage("/Index");
        }

    }
}
