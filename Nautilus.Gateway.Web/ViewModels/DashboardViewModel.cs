namespace Nautilus.Gateway.Web.ViewModels;

public class DashboardViewModel
{
    public string ApplicationName { get; set; } = string.Empty;

    public string Version { get; set; } = string.Empty;

    public string Environment { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string MachineName { get; set; } = string.Empty;

    public string CurrentTime { get; set; } = string.Empty;

    public string RequestId { get; set; } = string.Empty;
}