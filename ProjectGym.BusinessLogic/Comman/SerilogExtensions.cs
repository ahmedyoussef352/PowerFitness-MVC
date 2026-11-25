using Microsoft.AspNetCore.Builder;
using Serilog;

namespace ProjectGym.BusinessLogic.Comman;

public static class SerilogExtensions
{
    public static void AddBootstrapSerilog()
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateBootstrapLogger();
    }

    public static WebApplicationBuilder AddSerilogLogging(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, services, configuration) => configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services));

        return builder;
    }

    public static WebApplication UseSerilogMiddleware(this WebApplication app)
    {
        app.UseSerilogRequestLogging();
        return app;
    }
}