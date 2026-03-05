using EmployeeAPI.Dtos;

namespace EmployeeAPI.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                if (ex is FluentValidation.ValidationException)
                {
                    await httpContext.Response.WriteAsJsonAsync(
                        JsonResponse.Error(0, "ValidationException", errors: (ex as FluentValidation.ValidationException).Errors)
                    );
                }
                else
                {
                    await httpContext.Response.WriteAsJsonAsync(
                        JsonResponse.Error(0, ex.ToString())
                    );
                }

            }
        }
    }
}
