using System.Text.Json;
using Bibliotheque.Api.Client;
using Bibliotheque.Api.Ports;
using Bibliotheque.UI;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddKeyedScoped<HttpClient>("Api", (_,_) => new HttpClient { BaseAddress = new Uri(builder.Configuration["ApiUri"]!) });
builder.Services.AddScoped(sp => new ApiClient(
    sp.GetRequiredKeyedService<HttpClient>("Api"), 
    new JsonSerializerOptions().SetBibliothequeApiJsonSerializerOptions()));

await builder.Build().RunAsync();
