using Microsoft.EntityFrameworkCore;
using PikagramAPI;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

builder.Services.AddControllers();

// init DbContextu
builder.Services.AddDbContext<AppDbContext>(options =>
{
    // Connection String mám v appsettings.json
    options.UseLazyLoadingProxies().UseSqlite(builder.Configuration.GetConnectionString("MainDb"));
});

app.MapControllerRoute(
        name: "default",
        pattern: "api/{controller}/{action}/{id?}")
    .WithStaticAssets();

app.Run();
