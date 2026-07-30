using Microsoft.AspNetCore.Http;
using Nautilus.Gateway.Web.Models;


namespace Nautilus.Gateway.Web.Endpoints;

public static class GatewayEndpoints
{
    public static IEndpointRouteBuilder MapGatewayEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/info",
        (
            HttpContext context,
            ILoggerFactory loggerFactory
        ) =>
        {
            var logger =
                loggerFactory.CreateLogger("Gateway");

            var userGroup =
                context.Request.Headers["X-User-Group"]
                .FirstOrDefault()
                ?? "StandardUsers";

            var version =
                Environment.GetEnvironmentVariable("APPLICATION_VERSION")
                ?? "LOCAL";

            var machine =
                Environment.MachineName;

            logger.LogInformation(
                """
                ==============================
                Incoming Request

                User Group : {UserGroup}

                Version    : {Version}

                Machine    : {Machine}

                Correlation: {Correlation}

                ==============================
                """,
                userGroup,
                version,
                machine,
                context.TraceIdentifier);

            List<string> features;

            if (version.Equals("V2", StringComparison.OrdinalIgnoreCase))
            {
                features = new()
                {
                    "Worker Information",
                    "Worker Search",
                    "Worker Details",
                    "Job Information",
                    "Job Search",
                    "Job Dashboard"
                };
            }
            else
            {
                features = new()
                {
                 "Worker Information",
                "Worker Search",
                "Worker Details"
                };
            }

            return Results.Ok(
                new GatewayInfoResponse
                {
                    Message = "Gateway API Running",

                    Version = version,

                    Machine = machine,

                    UserGroup = userGroup,

                    ServerTime = DateTime.UtcNow,

                    Environment = "Kubernetes",

                    Features = features
                });

        });

        return app;
    }
}