using Microsoft.AspNetCore.Authentication.Cookies;
using Zoologico.ApiConsumer;
using Zoologico.Modelos;

public class Program
{
    public static void Main(string[] args)
    {
        // Set the REST API endpoint base URL
        Crud<Usuario>.UrlBase = Environment.GetEnvironmentVariable("API_BASE_URL") ?? "http://localhost:5051/api/";

        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();

        // Register ASP.NET Core Cookie Authentication
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromHours(4);
            });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        // Middleware to inject the authenticated user's email into the API consumer headers
        app.Use(async (context, next) =>
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                CrudConfig.CurrentUserEmail = context.User.Identity.Name ?? string.Empty;
            }
            else
            {
                CrudConfig.CurrentUserEmail = string.Empty;
            }
            await next();
        });

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}