namespace LeaveManagement.API.Middleware.Interfaces
{
    public interface IJwtMiddleware
    {
        Task InvokeAsync(HttpContext context);
    }
}
