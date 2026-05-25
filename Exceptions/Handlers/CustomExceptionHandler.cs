
using API.Exceptions.Custom;
using Microsoft.AspNetCore.Diagnostics;

namespace API.Exceptions.Handlers
{
    public class CustomExceptionHandler : IExceptionHandler
    {
        private int GetStatusCode(Exception exception)=> exception switch 
        {
            UserNotExistException or RefreshTokenExpiredException=>StatusCodes.Status401Unauthorized,
            UserWithTheSameEmailExistException=>StatusCodes.Status409Conflict,
            _=>StatusCodes.Status500InternalServerError
        };
        
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var status = GetStatusCode(exception);
            httpContext.Response.StatusCode = status;
            await httpContext.Response.WriteAsJsonAsync(exception.Message);
            return true;
        }
    }
}