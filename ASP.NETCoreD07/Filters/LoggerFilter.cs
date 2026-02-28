using Microsoft.AspNetCore.Mvc.Filters;

namespace ASP.NETCoreD07.Filters
{
    public class LoggerFilter : Attribute, IAsyncActionFilter
    {
        private readonly ILogger<LoggerFilter> _logger;

        public LoggerFilter(ILogger<LoggerFilter> logger)
        {
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var actionName = context.ActionDescriptor.DisplayName;

            _logger.LogInformation($"Action {actionName} started at {DateTime.Now}");
            _logger.LogWarning($"Action {actionName} started at {DateTime.Now}");
            _logger.LogDebug($"Action {actionName} started at {DateTime.Now}");
            await next();
            _logger.LogInformation($"Action {actionName} executed at {DateTime.Now}");
            _logger.LogWarning($"Action {actionName} executed at {DateTime.Now}");
            _logger.LogDebug($"Action {actionName} executed at {DateTime.Now}");
        }
    }
}
