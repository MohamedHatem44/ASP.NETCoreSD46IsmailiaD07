using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ASP.NETCoreD07.Filters
{
    public class ValidateModelFilter : Attribute, IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            // No action needed after the action executes.
        }
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // No action needed before the action executes.
            if (!context.ModelState.IsValid)
            {
                // 400 Bad Request with validation errors
                context.Result = new BadRequestObjectResult(context.ModelState);
            }
        }
    }
}
