using Microsoft.EntityFrameworkCore;
using ProjectGym.BusinessLogic;
using ProjectGym.BusinessLogic.Comman;
using ProjectGym.DataAccess;
using ProjectGym.DataAccess.Data.Contexts;

SerilogExtensions.AddBootstrapSerilog();

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogLogging();
// Add services to the container.

// Add DbContext

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddGymDataAccess(connectionString);

builder.Services.AddGymBusinessLogic();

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
app.UseRouting();

app.UseSerilogMiddleware();
//app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateAsyncScope();

    var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

    // await dbContext.Database.MigrateAsync();

    //await DatabaseSeeder.SeedAllAsync(dbContext);
}

app.Run();
