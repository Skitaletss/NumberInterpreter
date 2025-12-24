namespace NumberInterpreter.Middleware
{
    public class RangeCheckMiddleware
    {
        private readonly RequestDelegate _next;
        private const int MinValue = 1;
        private const int MaxValue = 100000;

        public RangeCheckMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Items["ParsedNumber"] is not int number)
            {
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("Internal error: Number not parsed.");
                return;
            }

            if (number < MinValue || number > MaxValue)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync($"Number {number} is out of range. Please provide a number between {MinValue} and {MaxValue}.");
                return;
            }

            await _next(context);
        }
    }
}
