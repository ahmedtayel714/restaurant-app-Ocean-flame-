using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Restuarant.Filters
{
    /// <summary>
    /// Runs before every handler (GET and POST) of the pages under /Admin, except the login page,
    /// and sends visitors without an admin session to the login page.
    /// </summary>
    public class AdminAuthPageFilter : IPageFilter
    {
        public void OnPageHandlerSelected(PageHandlerSelectedContext context) { }

        public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {
            var path = context.ActionDescriptor.ViewEnginePath;
            if (string.Equals(path, "/Admin/Login", StringComparison.OrdinalIgnoreCase))
                return;

            if (context.HttpContext.Session.GetString("AdminLoggedIn") != "true")
                context.Result = new RedirectToPageResult("/Admin/Login");
        }

        public void OnPageHandlerExecuted(PageHandlerExecutedContext context) { }
    }

    /// <summary>
    /// Returns 401 Unauthorized for API actions that expose customer data unless an admin is logged in.
    /// </summary>
    public class AdminOnlyAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.Session.GetString("AdminLoggedIn") != "true")
                context.Result = new UnauthorizedResult();
        }
    }
}
