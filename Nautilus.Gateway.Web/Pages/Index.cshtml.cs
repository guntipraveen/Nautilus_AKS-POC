using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using Nautilus.Gateway.Web.Configuration;
using Nautilus.Gateway.Web.ViewModels;

namespace Nautilus.Gateway.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationSettings _settings;

    public DashboardViewModel Dashboard { get; private set; } = new();

    public IndexModel(IOptions<ApplicationSettings> settings)
    {
        _settings = settings.Value;
    }

    public void OnGet()
    {
        // Read version from environment variable.
        // If not available, fall back to appsettings.json.
        var version = Environment.GetEnvironmentVariable("APPLICATION_VERSION")
                      ?? _settings.Version
                      ?? "Unknown";

        Dashboard = new DashboardViewModel
        {
            ApplicationName = _settings.ApplicationName,
            Version = version,
            Environment = _settings.Environment,
            Status = _settings.Status,
            MachineName = Environment.MachineName,
            CurrentTime = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt"),
            RequestId = HttpContext.TraceIdentifier
        };
    }
}