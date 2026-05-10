
namespace FNT_Api_Banner.Middleware
{
    public static class LogginConfiguration
    {
        public static void AddLogging(this WebApplicationBuilder builder)
        {
            builder.Host.UseSerilog();
            builder.Services.AddLogging(x => x.AddSerilog());
            builder.Logging.AddConsole();
        }

        public static Serilog.Core.Logger AddLoggerConfiguration(this WebApplication app)
        {
            var filepath = AppContext.BaseDirectory;
            return new LoggerConfiguration()
                .MinimumLevel.Is(LogEventLevel.Information)
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.Async(x =>
                {
                    if (Constants.IsInDevelopment)
                    {
                        x.Console();
                    }

                })
                .WriteTo.Conditional(x => x.Level is LogEventLevel.Information or LogEventLevel.Warning, conf =>
                {
                    conf.Async(x =>
                    {
                        x.File($"{filepath}\\Security_.log",
                            rollingInterval: RollingInterval.Day,
                            rollOnFileSizeLimit: true,
                            retainedFileCountLimit: 2,
                            fileSizeLimitBytes: 100 * 1024 * 1024);
                    });
                })                
                .CreateLogger();
        }
    }
}
