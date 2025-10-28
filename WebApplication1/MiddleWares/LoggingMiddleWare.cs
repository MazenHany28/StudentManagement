using System.Diagnostics;

namespace WebApplication1.MiddleWares
{
    public class LoggingMiddleWare
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleWare> _logger;
        

        public LoggingMiddleWare(RequestDelegate next, ILogger<LoggingMiddleWare> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context) {

            var _stopwatch=Stopwatch.StartNew();
            _logger.LogInformation($"Method {context.Request.Method}, Path {context.Request.Path}");
            await _next(context);
            _stopwatch.Stop();
            _logger.LogInformation($"request took {_stopwatch.ElapsedMilliseconds} milliseconds");
            _logger.LogInformation($"status: {context.Response.StatusCode}");
        
        }

    }
}
