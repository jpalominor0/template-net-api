
namespace FNT_Persistence.Context
{
    public class UnitOfWorkUcci : IUnitOfWorkUcci
    {
        private readonly UcciContext _context;
        private readonly IDbConnection dbConnection;
        
        public IUsuarioRepository Usuario { get; }
        public ITipoDocumentoRepository TipoDocumento { get; }
        public IUbigeoRepository Ubigeo { get; }
        public IColegioRepository Colegio { get; }

        public IPersonaRepository Persona { get; }
        public IComprobantesApecRepository ComprobantesApec { get; }

        public UnitOfWorkUcci(UcciContext _context,
                          IUbigeoRepository ubigeoRepository,
                          IColegioRepository colegioRepository,
                          IPersonaRepository personaRepository,
                          ITipoDocumentoRepository tipoDocumentoRepository,
                          IUsuarioRepository usuarioRepository,
                          IComprobantesApecRepository comprobantesApecRepository
                         )
        {
            this._context = _context ?? throw new ArgumentNullException(nameof(_context));
            dbConnection = _context.Database.GetDbConnection();

            Ubigeo = ubigeoRepository;            
            Colegio = colegioRepository;
            Persona = personaRepository;
            TipoDocumento = tipoDocumentoRepository;
            Usuario = usuarioRepository;
            ComprobantesApec = comprobantesApecRepository;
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
