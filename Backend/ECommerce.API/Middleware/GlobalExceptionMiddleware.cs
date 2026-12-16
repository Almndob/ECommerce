
using ECommerce.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Continue processing the HTTP request.
                await _next(context);
            }
            catch (Exception exception)
            {
                // Log the exception.
                _logger.LogError(
                    exception,
                    "An unexpected error occurred.");

                // Handle the exception and return an HTTP response.
                await HandleExceptionAsync(context, exception);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            if (context.Response.HasStarted)
            {
                throw exception;
            }

            var statusCode = exception switch
            {
                UnauthorizedException =>
                    StatusCodes.Status401Unauthorized,

                NotFoundException =>
                    StatusCodes.Status404NotFound,

                ValidationException =>
                    StatusCodes.Status400BadRequest,

                _ => StatusCodes.Status500InternalServerError
            };

            var message = statusCode ==
                          StatusCodes.Status500InternalServerError
                ? "An unexpected server error occurred."
                : exception.Message;

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var response = new ProblemDetails
            {
                Status = statusCode,
                Title = statusCode switch
                {
                    400 => "Bad Request",
                    401 => "Unauthorized",
                    404 => "Not Found",
                    _ => "Internal Server Error"
                },
                Detail = message
            };

            response.Extensions["traceId"] =
                context.TraceIdentifier;

            await context.Response.WriteAsJsonAsync(
                response,
                context.RequestAborted);
        }
    }
}
