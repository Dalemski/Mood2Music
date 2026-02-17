using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PresentationLayer.Pages
{
    public class LogOutPageModel : PageModel
    {
        public IActionResult OnGet()
        {
            HttpContext.Session.Clear(); 
            return RedirectToPage("/Index");
        }
    }
}