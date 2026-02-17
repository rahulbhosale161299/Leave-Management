namespace LeaveManagement.API.Middleware.Interfaces
{
    public interface IExceptionMiddleware
    {
        Task InvokeAsync(HttpContext context);
    }
}
