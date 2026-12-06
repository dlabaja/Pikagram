using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Blazorgram;
using Refit;
using PikagramClasslib.Services.Api;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

AddApiService<IMessageApi>();
AddApiService<ICommentsApi>();
AddApiService<IPostsApi>();
AddApiService<IUserApi>();

await builder.Build().RunAsync();
return;

void AddApiService<TClient>() where TClient : class =>
    builder.Services
        .AddRefitClient<TClient>()
        .ConfigureHttpClient(c => c.BaseAddress = new Uri("http://localhost:8001/"));