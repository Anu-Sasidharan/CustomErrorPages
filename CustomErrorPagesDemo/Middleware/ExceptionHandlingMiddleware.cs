namespace CustomErrorPagesDemo.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        public ExceptionHandlingMiddleware(
      RequestDelegate next,
      ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Try to process the request normally
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log full details (never expose these to the user!)
                _logger.LogError(ex,
          "Unhandled exception for request {Method} {Path}",
          context.Request.Method,
          context.Request.Path);

                // Redirect to the friendly error page
                context.Response.Redirect("/Error");
            }
        }
    }
}
