namespace NumberInterpreter.Middleware
{
    public class ParsingMiddleware
    {
        private readonly RequestDelegate _next;

        public ParsingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? numberStr = context.Request.Query["Number"];

            if (!int.TryParse(numberStr, out int number))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync($"Invalid number format: '{numberStr}'. Please provide a valid integer.");
                return;
            }

            context.Items["ParsedNumber"] = number;

            await _next(context);
        }
    }
}
