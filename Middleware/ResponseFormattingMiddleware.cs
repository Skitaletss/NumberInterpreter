namespace NumberInterpreter.Middleware
{
    public class ResponseFormattingMiddleware
    {
        private readonly RequestDelegate _next;

        public ResponseFormattingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Items["NumberInWords"] is not string words)
            {
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("Internal error: Conversion result not found.");
                return;
            }

            context.Response.ContentType = "text/html; charset=utf-8";
            
            string html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <title>Number Interpreter</title>
    <style>
        body {{
            font-family: 'Courier New', monospace;
            font-size: 48px;
            margin: 50px;
        }}
    </style>
</head>
<body>
Your number is {words}
</body>
</html>";

            await context.Response.WriteAsync(html);
        }
    }
}
