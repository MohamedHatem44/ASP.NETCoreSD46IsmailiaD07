using ASP.NETCoreD07.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NETCoreD07.Controllers
{
    public class FilterController : Controller
    {
        /*------------------------------------------------------------------*/
        [MyCustomActionFilter]
        public IActionResult Index1()
        {
            return Content("Hello from Index - Filter Controller");
        }
        /*------------------------------------------------------------------*/
        [MyCustomAsyncActionFilter]
        public IActionResult Index2()
        {
            return Content("Hello from Index - Filter Controller");
        }
        /*------------------------------------------------------------------*/
        [ExceptionFilter]
        public IActionResult Index3()
        {
            throw new Exception("This is a test exception.");
        }
        /*------------------------------------------------------------------*/
        [PerformanceTimerFilter]
        public IActionResult Index4()
        {
            Task.Delay(1000).Wait();
            return Content("Hello from Index - Filter Controller");
        }
        /*------------------------------------------------------------------*/
        //[ServiceFilter(typeof(LoggerFilter))] // Required Registration in Program.cs
        [TypeFilter(typeof(LoggerFilter))]
        public IActionResult Index5()
        {
            return Content("Hello from Index - Filter Controller");
        }
        /*------------------------------------------------------------------*/
    }
}
