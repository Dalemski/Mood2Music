using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessLayer.Services;
using DataAccessLayer.Models;
using System.Threading.Tasks;

namespace PresentationLayer.Pages
{
    public class LogInPageModel : PageModel
    {
        private readonly UserService _userService;

        [BindProperty]
        public LogInModel LogInModel { get; set; }

        public LogInPageModel(UserService userService)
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

            var user = await _userService.AuthenticateUserAsync(LogInModel.Email, LogInModel.Password);

            if (user == null)
            {
                TempData["ErrorMessage"] = "Invalid login attempt.";
                return Page();
            }

            HttpContext.Session.SetInt32("UserId", user.AccountId);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.Name);

            return RedirectToPage("/UserScreen");
        }
    }
}