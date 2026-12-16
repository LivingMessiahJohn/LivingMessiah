var builder = DistributedApplication.CreateBuilder(args);

// ToDo: Lot's of redundancy here with the blob configuration.

// Azure Storage + SpecialEvent DB configuration from User Secrets
var storageConnectionString = builder.Configuration["AzureStorageConnectionString"]
	?? throw new InvalidOperationException("AzureStorageConnectionString not configured in secrets");
var blobContainerName = builder.Configuration["BlobContainerName"]
	?? throw new InvalidOperationException("BlobContainerName not configured in secrets");
var specialEventConnectionString = builder.Configuration["SpecialEventConnectionString"]
	?? throw new InvalidOperationException("SpecialEventConnectionString not configured in secrets");

// Launch the Functions worker as a process. AddAzureFunctionsProject would provision
// Azurite in Docker for host storage, and Aspire aborts when Docker Desktop is not running.
// AzureWebJobsStorage uses the same account as blobs so the host does not need Azurite.
var apiService = builder.AddDotnetProject("api", "../Api/Api.csproj")
	.WithEnvironment("AzureStorageConnectionString", storageConnectionString)
	.WithEnvironment("AzureWebJobsStorage", storageConnectionString)
	.WithEnvironment("BlobContainerName", blobContainerName)
	.WithEnvironment("SpecialEventConnectionString", specialEventConnectionString);

#region custom URLs column
// Customize Aspire dashboard link labels only.
// Do NOT set ExcludeLaunchProfile = true here: that drops each project's launchSettings.json
// (applicationUrl → ASPNETCORE_URLS and ASPNETCORE_ENVIRONMENT=Development). Dashboard tabs
// still open, but Admin/Sukkot often fail to bind/load. Ports live in each project's https profile.
//
// PWA  → https://localhost:7211
// Admin → https://localhost:7191
// Sukkot → https://localhost:7201

const int PwaHttpsPort = 7211;
// Aspire DCP binds 7211 for the PWA resource even after that process stops.
// Skip it when using `dotnet watch` on the PWA (launch profile https-watch-pwa).
if (!bool.TryParse(builder.Configuration["ASPIRE_SKIP_PWA"], out var skipPwa) || !skipPwa)
{
	builder.AddDotnetProject("pwa", "../PWA/PWA.csproj")
		.WithReference(apiService)
		.WithUrlForEndpoint("https", url =>
		{
			url.DisplayText = $"PWA ({PwaHttpsPort})";
		});
}

const int AdminHttpsPort = 7191;
builder.AddDotnetProject("admin", "../Admin/Admin.csproj")
	.WithUrlForEndpoint("https", url =>
	{
		url.DisplayText = $"Admin ({AdminHttpsPort})";
	});

const int SukkotHttpsPort = 7201;
builder.AddDotnetProject("sukkot", "../Sukkot/Sukkot.csproj")
	.WithUrlForEndpoint("https", url =>
	{
		url.DisplayText = $"Sukkot ({SukkotHttpsPort})";
	});
#endregion

builder.Build().Run();
