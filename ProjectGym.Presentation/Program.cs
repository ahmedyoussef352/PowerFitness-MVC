using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using ProjectGym.BusinessLogic;
using ProjectGym.BusinessLogic.Comman;
using ProjectGym.DataAccess;
using ProjectGym.DataAccess.Data.Contexts;
using ProjectGym.DataAccess.Data.Seeder;
using ProjectGym.DataAccess.Entities.Identity;
using ProjectGym.BusinessLogic.Realtime;
using ProjectGym.Presentation.Hubs;
using ProjectGym.Presentation.Realtime;

SerilogExtensions.AddBootstrapSerilog();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();
    options.Filters.Add(
        new AuthorizeFilter(
            policy
            ));
});

builder.AddSerilogLogging();
// Add services to the container.

// Add DbContext

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddGymDataAccess(connectionString);

builder.Services.AddGymBusinessLogic();
builder.Services.AddSignalR();
builder.Services.AddScoped<IGymRealtimeNotifier, GymRealtimeNotifier>();

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(config =>
{
    config.Password.RequireDigit = true;
    config.Password.RequireLowercase = true;
    config.Password.RequireNonAlphanumeric = false;
    config.Password.RequireUppercase = true;
    config.Password.RequiredLength = 6;
    config.Password.RequiredUniqueChars = 1;
    config.User.RequireUniqueEmail = true;
}).AddEntityFrameworkStores<GymDbContext>()
  .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    //options.LoginPath = "/login";

    options.ExpireTimeSpan = TimeSpan.FromHours(10);

    options.SlidingExpiration = true;

    //options.LogoutPath = "";
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseSerilogMiddleware();

app.MapStaticAssets();

app.MapHub<GymHub>("/hubs/gym");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateAsyncScope();

    var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

    try
    {
        await dbContext.Database.MigrateAsync();
        await DatabaseSeeder.SeedAllAsync(userManager, roleManager, app.Configuration, dbContext);
    }
    catch (Exception exception)
    {
        logger.LogCritical(exception,
            "Database migration or seeding failed. The web host will start, but database-backed pages need a working SQL Server connection.");
    }
}

app.Run();


