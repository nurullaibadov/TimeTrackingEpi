using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TimeTracking.Domain.Entities;
using TimeTracking.Domain.Enums;
using TimeTracking.Infrastructure.Data;
using TimeTracking.Infrastructure.Identity;
namespace TimeTracking.API.Extensions;
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        var db=sp.GetRequiredService<AppDbContext>();
        var um=sp.GetRequiredService<UserManager<ApplicationUser>>();
        var rm=sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        await db.Database.MigrateAsync();
        foreach(var role in new[]{"SuperAdmin","Admin","Manager","Employee"})
            if(!await rm.RoleExistsAsync(role)) await rm.CreateAsync(new IdentityRole<Guid>(role));
        if(!await um.Users.AnyAsync())
        {
            async Task Create(string fn,string ln,string email,string pw,UserRole role,string rn)
            { var u=new ApplicationUser{FirstName=fn,LastName=ln,UserName=email,Email=email,EmailConfirmed=true,Role=role,IsActive=true}; var r=await um.CreateAsync(u,pw); if(r.Succeeded)await um.AddToRoleAsync(u,rn); }
            await Create("Super","Admin","superadmin@timetracker.com","Admin@123456",UserRole.SuperAdmin,"SuperAdmin");
            await Create("Admin","User","admin@timetracker.com","Admin@123456",UserRole.Admin,"Admin");
            var emp=new ApplicationUser{FirstName="John",LastName="Doe",UserName="john@timetracker.com",Email="john@timetracker.com",EmailConfirmed=true,Role=UserRole.Employee,Department="Engineering",Position="Developer",HourlyRate=50,IsActive=true};
            var res=await um.CreateAsync(emp,"Employee@123456");
            if(res.Succeeded)
            {
                await um.AddToRoleAsync(emp,"Employee");
                var client=new Client{Name="Demo Client",Email="client@demo.com",IsActive=true};
                db.Clients.Add(client); await db.SaveChangesAsync();
                var proj=new Project{Name="Demo Project",Code="DEMO-001",Color="#4F46E5",Status=ProjectStatus.Active,IsBillable=true,ClientId=client.Id,StartDate=DateTime.UtcNow.AddMonths(-1)};
                db.Projects.Add(proj); await db.SaveChangesAsync();
                db.ProjectMembers.Add(new ProjectMember{ProjectId=proj.Id,UserId=emp.Id}); await db.SaveChangesAsync();
            }
        }
    }
}
