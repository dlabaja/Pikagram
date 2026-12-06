using Microsoft.EntityFrameworkCore;
using PikagramAPI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// init DbContextu
builder.Services.AddDbContext<AppDbContext>(options =>
{
    // Connection String mám v appsettings.json
    options.UseLazyLoadingProxies().UseSqlite(builder.Configuration.GetConnectionString("MainDb"));
});

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();

app.Run();
