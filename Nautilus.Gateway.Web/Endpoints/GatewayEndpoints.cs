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

            //var version = userGroup.Equals("PilotUsers", StringComparison.OrdinalIgnoreCase)
			//	? "V2"
			//	: "V1";
			var version = Environment.GetEnvironmentVariable("APPLICATION_VERSION") ?? "Unknown";
            var machine =
                Environment.MachineName;

            logger.LogInformation(     "Incoming Request | UserGroup: {UserGroup} | Version: {Version} | Machine: {Machine} | Correlation: {Correlation}",     userGroup,     version,     machine,     context.TraceIdentifier);

            List<string> features;

            if (version.Equals("V3", StringComparison.OrdinalIgnoreCase))
            {
                features = new()
                {
                    "Worker Information",
                    "Worker Search",
                    "Worker Details",
                    "Job Information",
                    "Job Search",
                    "Job Dashboard",
					"Vessel Dashboard",
					"Vessel Search"
                };
            }
			else if (version.Equals("V2", StringComparison.OrdinalIgnoreCase))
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
		
		app.MapGet("/health", () =>
		{
			var version = Environment.GetEnvironmentVariable("APPLICATION_VERSION") ?? "Unknown";

			// Simulate a failed deployment for rollback testing
			if (version.Equals("V2", StringComparison.OrdinalIgnoreCase))
			{
				return Results.Problem(
					title: "Rollback Test",
					detail: "Simulated V2 failure",
					statusCode: StatusCodes.Status500InternalServerError);
			}

			return Results.Ok(new
			{
				Status = "Healthy",
				Version = version,
				Time = DateTime.UtcNow
			});
		});

        return app;
		
		
    }
}