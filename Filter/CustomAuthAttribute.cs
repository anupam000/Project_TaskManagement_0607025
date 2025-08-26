using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;

namespace Project_TaskManagement_0607025.Filter
{
    public class CustomAuthAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            if (string.IsNullOrEmpty(session.GetString("UserId")))
            {
                
                context.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "LogIn", action = "AddLogIn" }));
            }

            base.OnActionExecuting(context);
        }
    }
}
