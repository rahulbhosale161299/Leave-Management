namespace LeaveManagement.API.Middleware.Interfaces
{
    public interface ISecurityHeadersMiddleware
    {
        Task InvokeAsync(HttpContext context);
    }
}
