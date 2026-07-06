using System.Net;
using System.Text.Json;

namespace TodoApi.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next,ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    ex.Message);

                await HandleExceptionAsync(context,ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context,Exception exception)
        {
            context.Response.ContentType ="application/json";

            context.Response.StatusCode =(int)HttpStatusCode.InternalServerError;

            var response = new ErrorResponse
                {
                    StatusCode =context.Response.StatusCode,

                    Message ="Something went wrong."
                };

            var result =JsonSerializer.Serialize(response);

            await context.Response.WriteAsync(result);
        }
    }

    public class ErrorResponse
    {
        public int StatusCode
        {
            get;
            set;
        }

        public string Message
        {
            get;
            set;
        } = string.Empty;
    }
}