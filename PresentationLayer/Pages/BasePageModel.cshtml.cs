using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PresentationLayer.Pages
{
    public class BasePageModel : PageModel
    {
        public string UserName { get; private set; }

        public override void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
            {
                context.Result = new RedirectToPageResult("/LogIn");
            }
            else
            {
                UserName = HttpContext.Session.GetString("UserName");
            }
            base.OnPageHandlerExecuting(context);
        }
    }
}