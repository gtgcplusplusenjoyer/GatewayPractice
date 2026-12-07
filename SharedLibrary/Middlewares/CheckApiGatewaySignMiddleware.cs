using Microsoft.AspNetCore.Http;

namespace SharedLibrary.Middlewares
{
    public class CheckApiGatewaySignMiddleware
    {
        private readonly RequestDelegate _next;
        public CheckApiGatewaySignMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var signed = context.Request.Headers["ApiGateway"];

            if(signed.FirstOrDefault() == null ||
                context.Request.Headers["ApiGateway"] != "Signed")
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsync("Only api gateway request available");
                return;
            }

            else
            {
                await _next(context);
            }
        }
    }
}
