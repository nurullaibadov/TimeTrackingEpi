using System.Net;
using System.Text.Json;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Exceptions;
namespace TimeTracking.API.Middleware;
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger) { _next=next;_logger=logger; }
    public async Task InvokeAsync(HttpContext ctx) { try{await _next(ctx);}catch(Exception ex){_logger.LogError(ex,"Unhandled");await Handle(ctx,ex);} }
    private static async Task Handle(HttpContext ctx, Exception ex)
    {
        ctx.Response.ContentType="application/json";
        var (sc,resp)=ex switch
        {
            NotFoundException e=>(HttpStatusCode.NotFound,ApiResponse.Fail(e.Message)),
            ValidationException e=>(HttpStatusCode.BadRequest,ApiResponse.Fail("Validation failed",e.Errors.SelectMany(x=>x.Value))),
            ForbiddenException e=>(HttpStatusCode.Forbidden,ApiResponse.Fail(e.Message)),
            UnauthorizedException e=>(HttpStatusCode.Unauthorized,ApiResponse.Fail(e.Message)),
            BusinessException e=>(HttpStatusCode.BadRequest,ApiResponse.Fail(e.Message)),
            ConflictException e=>(HttpStatusCode.Conflict,ApiResponse.Fail(e.Message)),
            _=>(HttpStatusCode.InternalServerError,ApiResponse.Fail("An unexpected error occurred."))
        };
        ctx.Response.StatusCode=(int)sc;
        await ctx.Response.WriteAsync(JsonSerializer.Serialize(resp,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase}));
    }
}
