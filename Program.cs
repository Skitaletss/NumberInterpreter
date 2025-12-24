using NumberInterpreter.Middleware;
using NumberInterpreter.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<NumberToWordsService>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Request: {context.Request.Method} {context.Request.Path}{context.Request.QueryString}");
    await next();
    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Response: {context.Response.StatusCode}");
});

app.UseWhen(
    context => context.Request.Query.ContainsKey("Number"),
    appBuilder =>
    {
        appBuilder.UseMiddleware<ValidationMiddleware>();
        
        appBuilder.UseMiddleware<ParsingMiddleware>();
        
        appBuilder.UseMiddleware<RangeCheckMiddleware>();
   
        appBuilder.UseMiddleware<ConversionMiddleware>();
        
        appBuilder.UseMiddleware<ResponseFormattingMiddleware>();
    }
);

app.Run();
