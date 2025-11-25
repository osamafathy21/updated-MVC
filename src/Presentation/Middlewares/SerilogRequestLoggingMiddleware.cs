using Microsoft.AspNetCore.Http;
using Serilog;
using System.Diagnostics;
using ILogger = Serilog.ILogger;

namespace WebApplication1.Presentation.Middlewares
{
 public class SerilogRequestLoggingMiddleware
 {
 private readonly RequestDelegate _next;
 private readonly ILogger _logger;

 public SerilogRequestLoggingMiddleware(RequestDelegate next)
 {
 _next = next;
 _logger = Log.ForContext<SerilogRequestLoggingMiddleware>();
 }

 public async Task InvokeAsync(HttpContext context)
 {
 var sw = Stopwatch.StartNew();
 try
 {
 await _next(context);
 sw.Stop();
 _logger.Information("HTTP {Method} {Path} responded {StatusCode} in {Elapsed:0.000} ms",
 context.Request.Method,
 context.Request.Path,
 context.Response?.StatusCode,
 sw.Elapsed.TotalMilliseconds);
 }
 catch (Exception ex)
 {
 sw.Stop();
 _logger.Error(ex, "HTTP {Method} {Path} failed after {Elapsed:0.000} ms",
 context.Request.Method,
 context.Request.Path,
 sw.Elapsed.TotalMilliseconds);
 throw;
 }
 }
 }
}
