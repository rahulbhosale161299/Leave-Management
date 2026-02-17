namespace LeaveManagement.API.Middleware.Interfaces
{
    public interface IRequestLoggingMiddleware
    {
        Task InvokeAsync(HttpContext context);
    }
}
