using Microsoft.AspNetCore.Mvc.Filters;

namespace ASP.NETCoreD07.Filters
{
    public class MyCustomActionFilter : Attribute, IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Do something after the action executes.
            Console.WriteLine("Action executed");
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Do something before the action executes.
            Console.WriteLine("Action executing");
        }
    }
}
