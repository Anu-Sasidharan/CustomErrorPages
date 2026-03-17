using CustomErrorPagesDemo.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CustomErrorPagesDemo.Controllers
{
    public class ErrorController : Controller
    {
        private readonly ILogger<ErrorController> _logger;
        public ErrorController(ILogger<ErrorController> logger)
        {
            _logger = logger;
        }

        [Route("Error/{statusCode:int}")]
        public IActionResult HandleError(int statusCode)
        {
            _logger.LogWarning("HTTP Error {StatusCode} occurred. Path: {Path}",
                statusCode,
                HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath ?? "Unknown");
            var model = statusCode switch
            {
                404 => new ErrorViewModel
                {
                    StatusCode = 404,
                    Title = "Page Not Found",
                    Message = "An error has occurred. Please return to home page."
                },
                500 => new ErrorViewModel
                {
                    StatusCode = 500,
                    Title = "Internal Server Error",
                    Message = "An error has occurred. Please return to home page."
                },
                // All other errors fall into the general handler
                _ => new ErrorViewModel
                {
                    StatusCode = statusCode,
                    Title = "Something Went Wrong",
                    Message = "An error has occurred. Please return to home page."
                }

            };
            return statusCode switch
            {
                404 => View("Error404", model),
                500 => View("Error500", model),
                _ => View("GeneralError", model)
            };
        }

        [Route("Error")]
        public IActionResult HandleException()
        {
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            if (exceptionFeature != null)
            {
                _logger.LogError(exceptionFeature.Error,
                  "Unhandled exception at path: {Path}",
                  exceptionFeature.Path);
            }

            var model = new ErrorViewModel
            {
                StatusCode = 500,
                Title = "Unexpected Error",
                Message = "An error has occurred. Please return to home page.",
                RequestId = HttpContext.TraceIdentifier
            };

            return View("Error500", model);
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
