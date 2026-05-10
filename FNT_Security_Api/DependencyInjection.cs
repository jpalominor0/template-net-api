using FNT_Api_Banner.Endpoints;

namespace FNT_Api_Banner
{
    public static class DependencyInjection
    {
        public static IHostApplicationBuilder AddServiceDefaults(this WebApplicationBuilder builder)
        {
            //builder.AddServicesAzureKeyVault();
            builder.AddConfigurationHttpJsonOptions();
            return builder;
        }

        private static WebApplicationBuilder AddConfigurationHttpJsonOptions(this WebApplicationBuilder builder)
        {
            builder.Services.ConfigureHttpJsonOptions(x =>
            {
                x.SerializerOptions.TypeInfoResolverChain.Insert(0, NivelSerializerContext.Default);
            });

            return builder;
        }
    }
}
