using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pikagram.Services;
using PikagramAPI;
using PikagramClasslib.Models;
using PikagramClasslib.Services.Api;
using Refit;

var builder = WebApplication.CreateBuilder(args);

// nejsem si jistej jestli to něco změnilo, pořád musím refreshovat stránku
// ale už to nechce tak často restart, tak asi jo
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

builder.Services.AddRouting(options =>
{
    // url s uppercasem je odporný
    options.LowercaseUrls = true;
});

// tohle je prasárna a nemá to tady co dělat
// bez toho by mi ale nefungovala identita
// a nechci identitu přepisovat celou na backend
// nikde jinde v projektu už to nepoužívám, jenom tady kvůli initu
builder.Services.AddDbContext<AppDbContext>(options =>
{
    // Connection String mám v appsettings.json
    options.UseLazyLoadingProxies().UseSqlite(builder.Configuration.GetConnectionString("MainDb"));
});

// konfigurace identity
builder.Services.AddIdentity<User, IdentityRole<Guid>>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireDigit = false;
        options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyz0123456789-._";
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();


builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/account/login";
    options.LogoutPath = "/";
    options.AccessDeniedPath = "/";
});

// moje vlastní service na správu médií
builder.Services.AddScoped<MediaService>();

var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? throw new Exception("Chybí ti Api url");

AddApiService<IMessageApi>();
AddApiService<ICommentsApi>();
AddApiService<IPostsApi>();
AddApiService<IUserApi>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
}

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

// error handling stránka
app.UseStatusCodePagesWithReExecute("/error/{0}");

// posílá média přidaný za běhu
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// výchozí cesta
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
return;

// generuje mi api metody
void AddApiService<TClient>() where TClient : class =>
    builder.Services
        .AddRefitClient<TClient>()
        .ConfigureHttpClient(c => c.BaseAddress = new Uri(apiBaseUrl));