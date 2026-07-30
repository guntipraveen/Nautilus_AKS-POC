namespace Nautilus.Gateway.Web.Models;

public class GatewayInfoResponse
{
    public string Message { get; init; } = "";

    public string Version { get; init; } = "";

    public string Machine { get; init; } = "";

    public DateTime ServerTime { get; init; }

    public string UserGroup { get; init; } = "";

    public string Environment { get; init; } = "";

    public List<string> Features { get; init; } = new();
}