using Microsoft.EntityFrameworkCore;

namespace IMTP.Api.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // This is the optimistic concurrency catch (RowVersion collision)
                _logger.LogWarning(ex, "Concurrency conflict during inventory update");
                await HandleExceptionAsync(context, new Exception("This inventory item was updated by someone else at the exact same time. Please refresh and try again."), 409);
            }
            catch (InvalidOperationException ex)
            {
                await HandleExceptionAsync(context, ex, 409);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred");
                await HandleExceptionAsync(context, ex, 500);
            }
        }

        private static Task HandleExceptionAsync(
            HttpContext context,
            Exception exception,
            int statusCode)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            return context.Response.WriteAsJsonAsync(new
            {
                StatusCode = statusCode,
                Message = exception.Message,
                TraceId = context.TraceIdentifier
            });
        }
    }

}
