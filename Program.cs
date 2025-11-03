using FaithConnect.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Configure Firebase Service
builder.Services.AddSingleton<IFirebaseService, FirebaseService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBibleService, BibleService>();
builder.Services.AddScoped<ICommunityService, CommunityService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IPrayerService, PrayerService>();
builder.Services.AddScoped<ISermonService, SermonService>();
builder.Services.AddScoped<IDonationService, DonationService>();

// Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Home/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
    });

// Authorization with roles
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
    options.AddPolicy("Pastor", policy => policy.RequireRole("Pastor", "Admin"));
    options.AddPolicy("ContentCreator", policy => policy.RequireRole("ContentCreator", "Pastor", "Admin"));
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

// Create default admin user on startup
using (var scope = app.Services.CreateScope())
{
    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
    await authService.CreateDefaultAdminAsync();
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Additional routes
app.MapControllerRoute(
    name: "setup",
    pattern: "Setup/{action=CreateAdmin}");

app.MapControllerRoute(
    name: "admin",
    pattern: "Admin/{action=Dashboard}");

app.MapControllerRoute(
    name: "sermons",
    pattern: "Sermons/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "auth",
    pattern: "Auth/{action=Login}");

app.Run();