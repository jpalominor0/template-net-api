namespace FNT_Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddMapster();
            MapperConfiguration.Configure();
            services.AddScoped<NivelHandler>();
            services.AddScoped<SedeHandler>();
            services.AddScoped<FacultadHandler>();
            services.AddScoped<DepartamentoHandler>();
            services.AddScoped<UbigeoHandler>();
            services.AddScoped<ColegioHandler>();
            services.AddScoped<PersonaHandler>();
            services.AddScoped<AlumnoHandler>();
            services.AddScoped<MatriculaHandler>();
            services.AddScoped<ProgramaHandler>();
            services.AddScoped<TipoDocumentoHandler>();
            services.AddScoped<PeriodoHandler>();
            services.AddScoped<CuentaCorrienteBannerHandler>();
            services.AddScoped<AdmisionCIEHandler>();
            services.AddScoped<ComprobantesApecHandler>();
            return services;
        }


    }
}
