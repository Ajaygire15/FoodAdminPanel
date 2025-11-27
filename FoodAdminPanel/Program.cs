using FoodAdminPanel.Data;
using FoodAdminPanel.Repository;
using FoodAdminPanel.Middlewares; // for GlobalExceptionMiddleware
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Serilog;
using FoodAdminPanel.Models;

try
{
    // Step 1: Create builder and configure Serilog
    var builder = WebApplication.CreateBuilder(args);

    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
        .CreateLogger();

    builder.Host.UseSerilog();

    // Step 2: Add services
    builder.Services.AddControllersWithViews();

    // Database Context
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    // Add Session
    builder.Services.AddSession();

    // Configure Cookies
    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

    // Add Cookie Authentication
    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.LogoutPath = "/Account/Logout";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
            options.SlidingExpiration = true;
        });

    builder.Services.AddAuthorization();

    // Register Repositories
    builder.Services.AddScoped<MenuRepository>();
    builder.Services.AddScoped<TransactionRepository>();
    builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();

    // Step 3: Build App
    var app = builder.Build();

    // Step 4: Custom Global Exception Middleware
    app.UseMiddleware<GlobalExceptionMiddleware>();

    // Step 5: Built-in exception handler + status codes
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }
    app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

    // Step 6: Normal Middleware Pipeline
    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();
    app.UseSession();
    app.UseAuthentication();
    app.UseAuthorization();

    // Step 7: Default Route
    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Account}/{action=Login}/{id?}");

    Log.Information("FoodAdminPanel started successfully!");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "The FoodAdminPanel application failed to start.");
}
finally
{
    Log.CloseAndFlush();
}
