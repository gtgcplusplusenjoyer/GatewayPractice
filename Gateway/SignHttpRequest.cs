namespace Gateway
{
    public class SignHttpRequest
    {
        private readonly RequestDelegate _next;
        public SignHttpRequest(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            context.Request.Headers["ApiGateway"] = "Signed";
            await _next(context);
        }
    }
}
