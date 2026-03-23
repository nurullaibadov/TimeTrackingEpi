using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TimeTracking.Application.Interfaces.Repositories;
using TimeTracking.Application.Interfaces.Services;
using TimeTracking.Infrastructure.Data;
using TimeTracking.Infrastructure.Identity;
using TimeTracking.Infrastructure.Repositories;
using TimeTracking.Infrastructure.Services;
namespace TimeTracking.Infrastructure;
public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(opt=>opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection")??throw new InvalidOperationException("No connection string."),b=>b.MigrationsAssembly("TimeTracking.Infrastructure")));
        services.AddIdentity<ApplicationUser,IdentityRole<Guid>>(opt=>{opt.Password.RequireDigit=true;opt.Password.RequiredLength=8;opt.Password.RequireUppercase=true;opt.Password.RequireLowercase=true;opt.Password.RequireNonAlphanumeric=false;opt.User.RequireUniqueEmail=true;opt.Lockout.DefaultLockoutTimeSpan=TimeSpan.FromMinutes(15);opt.Lockout.MaxFailedAccessAttempts=5;}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
        services.AddAuthentication(opt=>{opt.DefaultAuthenticateScheme=JwtBearerDefaults.AuthenticationScheme;opt.DefaultChallengeScheme=JwtBearerDefaults.AuthenticationScheme;}).AddJwtBearer(opt=>{opt.TokenValidationParameters=new TokenValidationParameters{ValidateIssuer=true,ValidateAudience=true,ValidateLifetime=true,ValidateIssuerSigningKey=true,ValidIssuer=configuration["Jwt:Issuer"],ValidAudience=configuration["Jwt:Audience"],IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)),ClockSkew=TimeSpan.Zero};opt.Events=new JwtBearerEvents{OnAuthenticationFailed=ctx=>{if(ctx.Exception is SecurityTokenExpiredException)ctx.Response.Headers["Token-Expired"]="true";return Task.CompletedTask;}};});
        services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork,UnitOfWork>();
        services.AddScoped<ITokenService,TokenService>();
        services.AddScoped<IEmailService,EmailService>();
        services.AddScoped<IAuthService,AuthService>();
        services.AddScoped<IUserService,UserService>();
        services.AddScoped<IProjectService,ProjectService>();
        services.AddScoped<ITaskService,TaskService>();
        services.AddScoped<ITimeEntryService,TimeEntryService>();
        services.AddScoped<IReportService,ReportService>();
        return services;
    }
}
