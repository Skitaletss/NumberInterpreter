namespace NumberInterpreter.Middleware
{
    public class ValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public ValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Query.ContainsKey("Number"))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Parameter 'Number' is required. Usage: /Number?Number=95");
                return;
            }

            await _next(context);
        }
    }
}
