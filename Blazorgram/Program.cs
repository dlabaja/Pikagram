using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Blazorgram;
using PikagramClasslib.Services;
using Refit;
using PikagramClasslib.Services.Api;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

var apiBaseUrl = "http://localhost:8001/";
builder.Services.AddScoped<MediaUrlService>(x => new MediaUrlService(apiBaseUrl));

AddApiService<IMessageApi>();
AddApiService<ICommentsApi>();
AddApiService<IPostsApi>();
AddApiService<IUserApi>();

await builder.Build().RunAsync();
return;

void AddApiService<TClient>() where TClient : class =>
    builder.Services
        .AddRefitClient<TClient>()
        .ConfigureHttpClient(c => c.BaseAddress = new Uri(apiBaseUrl));