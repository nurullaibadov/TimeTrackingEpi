using Microsoft.OpenApi.Models;
namespace TimeTracking.API.Extensions;
public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(c=>{ c.SwaggerDoc("v1",new OpenApiInfo{Title="TimeTracking API",Version="v1",Description="ASP.NET Core 8 Onion Architecture"}); c.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme{Name="Authorization",Type=SecuritySchemeType.ApiKey,Scheme="Bearer",BearerFormat="JWT",In=ParameterLocation.Header,Description="Enter: Bearer {token}"}); c.AddSecurityRequirement(new OpenApiSecurityRequirement{{new OpenApiSecurityScheme{Reference=new OpenApiReference{Type=ReferenceType.SecurityScheme,Id="Bearer"}},Array.Empty<string>()}}); });
        return services;
    }
    public static IApplicationBuilder UseSwaggerDocumentation(this IApplicationBuilder app) { app.UseSwagger(); app.UseSwaggerUI(c=>{c.SwaggerEndpoint("/swagger/v1/swagger.json","TimeTracking API v1");c.RoutePrefix="swagger";}); return app; }
}
