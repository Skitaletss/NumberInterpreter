using NumberInterpreter.Services;

namespace NumberInterpreter.Middleware
{
    public class ConversionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly NumberToWordsService _numberToWordsService;

        public ConversionMiddleware(RequestDelegate next, NumberToWordsService numberToWordsService)
        {
            _next = next;
            _numberToWordsService = numberToWordsService;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Items["ParsedNumber"] is not int number)
            {
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("Internal error: Number not found.");
                return;
            }

            string words = _numberToWordsService.ConvertToWords(number);
            
            context.Items["NumberInWords"] = words;

            await _next(context);
        }
    }
}
