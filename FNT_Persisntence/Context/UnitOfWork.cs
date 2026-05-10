

using FNT_Domain.AdmisionAggregates.Interface;
using FNT_Domain.CuentaCorrienteAggregates.Interface;

namespace FNT_Persistence.Context
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AcademicContext _context;
        private readonly IDbConnection dbConnection;
        
        public IProgramaRepository Programa { get; }
        public IAlumnoRepository Alumno { get; }
        public INivelRepository Nivel {  get; }
        public ISedeRepository Sede { get; }
        public IFacultadRepository Facultad { get; }
        public IDepartamentoRepository Departamento { get; }
        public IMatriculaRepository Matricula { get; }
        public IPeriodoRepository Periodo { get; }
        public ICuentaCorrienteBannerRepository CuentaCorrienteBanner { get; }

        public IAdmisionCIERepository AdmisionCIE { get; }

        public UnitOfWork(AcademicContext _context,                      
                          INivelRepository nivelRepository,
                          ISedeRepository sedeRepository,
                          IFacultadRepository facultadRepository,
                          IDepartamentoRepository departamentoRepository,
                          IAlumnoRepository alumnoRepository,
                          IMatriculaRepository matriculaRepository,
                          IProgramaRepository programaRepository,
                          IPeriodoRepository periodoRepository,
                          ICuentaCorrienteBannerRepository cuentaCorrienteBannerRepository,
                          IAdmisionCIERepository admisionCIERepository
                         )
        {
            this._context = _context ?? throw new ArgumentNullException(nameof(_context));
            dbConnection = _context.Database.GetDbConnection();

            Nivel = nivelRepository;
            Sede = sedeRepository;
            Facultad = facultadRepository;
            Departamento = departamentoRepository;
            Alumno = alumnoRepository;
            Matricula = matriculaRepository;
            Programa = programaRepository;
            Periodo = periodoRepository;
            CuentaCorrienteBanner = cuentaCorrienteBannerRepository;
            AdmisionCIE = admisionCIERepository;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
        }

        public IDbTransaction BeginTransaction()
        {
            if (dbConnection.State == ConnectionState.Closed)
            {
                dbConnection.Open();
            }

            return dbConnection.BeginTransaction();
        }
    }
}
