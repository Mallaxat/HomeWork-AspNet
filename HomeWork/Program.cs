using Microsoft.Extensions.FileProviders;

bool usePublic = args.Contains("--Task_2");
bool reverseOrder = args.Contains("--Task_1_Reversed");

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args.Where(arg => arg is not ("--Task_2" or "--Task_1_Reversed")).ToArray(),
    WebRootPath = usePublic ? "Public" : "wwwroot"
});

if (usePublic)
{
    builder.WebHost.UseStaticWebAssets();
    builder.Configuration["DisableStaticAssetNotFoundRuntimeFallback"] = "true";
}

var app = builder.Build();

// Task_1
if (!usePublic)
{
    if (reverseOrder)
    {
        app.UseStaticFiles();
        app.UseDefaultFiles();
    }
    else
    {
        app.UseDefaultFiles();
        app.UseStaticFiles();
    }

    app.MapGet("/Task_1", () => Results.Redirect("/"));
}

// Task_2
if (usePublic)
{
    app.MapStaticAssets();
    app.MapGet("/Task_2", () => Results.Redirect("/Task_2/index.html"));
}

// Task_3
string sharedPath = app.Configuration["SharedFilesPath"]?? Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "SharedFiles"));
using var sharedFiles = new PhysicalFileProvider(sharedPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = sharedFiles,
    RequestPath = "/shared"
});

app.MapGet("/Task_3", () => Results.Redirect("/shared/index.html"));

app.Run();
