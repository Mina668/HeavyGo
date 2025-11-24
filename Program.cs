using HeavyGo_Project.Hubs;
using HeavyGo_Project.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HeavyGo_Project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<HeavyGoContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddIdentity<AspNetUser, IdentityRole>()
                .AddEntityFrameworkStores<HeavyGoContext>()
                .AddDefaultTokenProviders();




            builder.Services.AddControllersWithViews();
            builder.Services.AddSignalR();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=LandingPage}/{action=Index}/{id?}");
            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=LandingPage}/{action=Index}/{id?}")
                .WithStaticAssets();

            using(var scope = app.Services.CreateScope())
            {
                var rolesManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var roles = new[] { "Admin", "Client", "Driver" };
                foreach (var role in roles)
                {
                    if (!rolesManager.RoleExistsAsync(role).Result)
                    {
                        rolesManager.CreateAsync(new IdentityRole(role)).Wait();
                    }
                }
            }
            using (var scope = app.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AspNetUser>>();
                string adminEmail = "admin@admin.com";
                string password = "Test@123";
                if (userManager.FindByEmailAsync(adminEmail) == null)
                {
                    var adminUser = new AspNetUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail
                    };


                    userManager.CreateAsync(adminUser, password).Wait();
                    userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
            app.MapHub<LocationHub>("/locationHub");
            app.Run();
        }
    }
}
