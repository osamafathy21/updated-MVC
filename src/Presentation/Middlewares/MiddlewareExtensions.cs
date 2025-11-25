using Microsoft.AspNetCore.Builder;

namespace WebApplication1.Presentation.Middlewares
{
 public static class MiddlewareExtensions
 {
 public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
 {
 return builder.UseMiddleware<ExceptionHandlingMiddleware>();
 }

 public static IApplicationBuilder UseSerilogRequestLogging(this IApplicationBuilder builder)
 {
 return builder.UseMiddleware<SerilogRequestLoggingMiddleware>();
 }
 }
}
