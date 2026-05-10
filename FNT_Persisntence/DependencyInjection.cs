using FNT_Domain.AdmisionAggregates.Interface;
using FNT_Domain.CuentaCorrienteAggregates.Interface;
using FNT_Persistence.Repository;

namespace FNT_Persistence
{
    public static class DependencyInjection
    {
        private static readonly ILoggerFactory loggerFactory = new LoggerFactory(new[] { new DebugLoggerProvider() });

        public static IServiceCollection AddInfraestructureService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddPersistenceDependency(configuration);
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddTransient<INivelRepository, NivelRepository>();
            services.AddTransient<ISedeRepository, SedeRepository>();
            services.AddTransient<IFacultadRepository, FacultadRepository>();
            services.AddTransient<IDepartamentoRepository, DepartamentoRepository>();
            services.AddTransient<IAlumnoRepository, AlumnoRepository>();
            services.AddTransient<IMatriculaRepository, MatriculaRepository>();
            services.AddTransient<IProgramaRepository, ProgramaRepository>();
            services.AddTransient<IPeriodoRepository, PeriodoRepository>();

            services.AddScoped<IUnitOfWorkUcci, UnitOfWorkUcci>();
            services.AddTransient<IUbigeoRepository, UbigeoRepository>();
            services.AddTransient<IColegioRepository, ColegioRepository>();
            services.AddTransient<IPersonaRepository, PersonaRepository>();
            services.AddTransient<ITipoDocumentoRepository, TipoDocumentosRepository>();
            services.AddTransient<ICuentaCorrienteBannerRepository, CuentaCorrienteBannerRepository>();
            services.AddTransient<IAdmisionCIERepository, AdmissionCIERepository>();
            services.AddTransient<IUsuarioRepository, UsuarioRepository>();
            services.AddTransient<IComprobantesApecRepository, ComprobantesApecRepository>();
            return services;
        }

        private static IServiceCollection AddPersistenceDependency(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AcademicContext>(x =>
            {
                x.UseLoggerFactory(loggerFactory);
                x.EnableSensitiveDataLogging();
                x.EnableDetailedErrors().LogTo(Console.WriteLine, LogLevel.Debug);

                x.UseOracle(Secrets.secretos.BannerDatabaseConecctionString);
                x.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

            });

            services.AddDbContext<UcciContext>(x =>
            {
                x.UseLoggerFactory(loggerFactory);
                x.EnableSensitiveDataLogging();
                x.EnableDetailedErrors().LogTo(Console.WriteLine, LogLevel.Debug);

                x.UseSqlServer(Secrets.secretos.UcciDatabaseConecctionString);
                x.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

            });

            return services;
        }        
    }
}
