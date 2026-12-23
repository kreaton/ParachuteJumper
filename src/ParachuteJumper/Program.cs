using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using ParachuteJumper;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var host = builder.Build();
Language.Danish = await host.Services.GetRequiredService<IJSRuntime>().InvokeAsync<string>("parachute.language") == "da";

await host.RunAsync();
