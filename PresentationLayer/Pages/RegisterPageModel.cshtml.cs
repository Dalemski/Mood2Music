using BusinessLayer.Services;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace PresentationLayer.Pages
{
    public class RegisterPageModel : PageModel
    {
        private readonly UserService _userService;

        [BindProperty]
        public RegisterModel RegisterModel { get; set; }

        public RegisterPageModel(UserService userService)
        {
            _userService = userService;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (await _userService.IsEmailInUseAsync(RegisterModel.Email))
            {
                ModelState.AddModelError("RegisterModel.Email", "Email is already in use.");
                return Page();
            }

            await _userService.RegisterUserAsync(RegisterModel);



            return RedirectToPage("/LogIn");
        }
    }
}