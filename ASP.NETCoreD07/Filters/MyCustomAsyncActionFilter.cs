using Microsoft.AspNetCore.Mvc.Filters;

namespace ASP.NETCoreD07.Filters
{
    public class MyCustomAsyncActionFilter : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync
            (ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Do something before the action executes.
            Console.WriteLine("Action executing");


            await next();

            // Do something after the action executes.
            Console.WriteLine("Action executed");
        }
    }
}
