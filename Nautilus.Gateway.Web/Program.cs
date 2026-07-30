using Nautilus.Gateway.Web.Configuration;
using Nautilus.Gateway.Web.Endpoints;
using Nautilus.Gateway.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Logging.AddDebug();

builder.Logging.AddConsole();

builder.Logging.AddDebug();
builder.Services.Configure<ApplicationSettings>(
    builder.Configuration.GetSection("Application"));


// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.UseCorrelationId();
app.MapGet("/", context =>
{
    context.Response.Redirect("/Login");
    return Task.CompletedTask;
});
app.MapRazorPages()
   .WithStaticAssets();
app.MapGatewayEndpoints();

app.Run();
