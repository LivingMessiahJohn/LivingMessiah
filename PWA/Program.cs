using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using PWA;
using PWA.Components.Moon.Data;
using PWA.Components.Omer.Data;
using PWA.Features.FeastDayPlanner.Data;
using Toolbelt.Blazor.Extensions.DependencyInjection;
using Serilog;
using Serilog.Core;
using PWA.Features.Home.Shabbat.Teaching.Data;
using PWA.Features.SpecialEvents.Data;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Configure Serilog for WebAssembly (logs to browser console)
/*
Log.Logger = new LoggerConfiguration()
	.MinimumLevel.Is(builder.HostEnvironment.IsDevelopment()
		? Serilog.Events.LogEventLevel.Debug
		: Serilog.Events.LogEventLevel.Information)
	.WriteTo.BrowserConsole()
	.CreateLogger();
*/

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Use Azure Function API for blob operations
// When running under Aspire, the API endpoint is provided via service discovery
// In production (Azure Static Web Apps), the API is at the same base address


//var apiBaseAddress = "http://localhost:1"; // For testing, make  wrong port
var apiBaseAddress = builder.Configuration["services:api:https:0"] 
	?? builder.Configuration["services:api:http:0"]
	?? (builder.HostEnvironment.IsDevelopment() 
		? "http://localhost:7071"  // Fallback for running PWA standalone
		: builder.HostEnvironment.BaseAddress);  // Same as app base address in production

builder.Services.AddBlobApiService(apiBaseAddress);
builder.Services.AddSpecialEventsApiService(apiBaseAddress);
builder.Services.AddMoon();
builder.Services.AddOmer();
builder.Services.AddFeastDayPlanner();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
//builder.Services.AddScoped<MarkdownService>();
builder.Services.AddPWAUpdater();

var host = builder.Build();

// BrowserConsole() with no runtime constructs a second WebAssembly JS runtime.
// Module imports then return a null IJSObjectReference, so pass the host runtime.
Log.Logger = new LoggerConfiguration()
		.MinimumLevel.Information()
		.WriteTo.BrowserConsole(jsRuntime: host.Services.GetRequiredService<IJSRuntime>())
		.CreateLogger();

host.Services.GetRequiredService<ILoggerFactory>().AddSerilog(Log.Logger, dispose: true);

Log.Information("API Base Address: {ApiBaseAddress}", apiBaseAddress);
Log.Information("PWA WebAssembly App Starting...");

try
{
	await host.RunAsync();
	Log.Information("PWA WebAssembly App Stopped cleanly");
}
catch (Exception ex)
{
	Log.Fatal(ex, "PWA WebAssembly App terminated unexpectedly");
	throw;
}
finally
{
	await Log.CloseAndFlushAsync();
}
