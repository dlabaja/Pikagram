using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using PikagramAPI;
using PikagramAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// init DbContextu
builder.Services.AddDbContext<AppDbContext>(options =>
{
    // Connection String mám v appsettings.json
    options.UseLazyLoadingProxies().UseSqlite(builder.Configuration.GetConnectionString("MainDb"));
});

// moje vlastní service na správu médií
builder.Services.AddScoped<MediaService>();

var app = builder.Build();

var webRoot = Path.Combine(app.Environment.ContentRootPath, "wwwroot");
string[] mediaFolders =
[
    Path.Combine(webRoot, "media"),
    Path.Combine(webRoot, "media", "avatars"),
    Path.Combine(webRoot, "media", "backgrounds"),
    Path.Combine(webRoot, "media", "posts")
];

foreach (var folder in mediaFolders)
{
    Directory.CreateDirectory(folder);
}

app.UseStaticFiles();

app.UseAuthorization();
app.MapControllers();

app.Run();
