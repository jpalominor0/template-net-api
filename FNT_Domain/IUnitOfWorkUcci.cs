
using FNT_Domain.ComprobantesApecAggregates.Interface;

namespace FNT_Domain
{
    public interface IUnitOfWorkUcci : IDisposable
    {
        IUsuarioRepository Usuario { get; }
        ITipoDocumentoRepository TipoDocumento { get; }
        IPersonaRepository Persona {  get; }
        IUbigeoRepository Ubigeo {  get; }
        IColegioRepository Colegio { get; }
        IComprobantesApecRepository ComprobantesApec { get; }
        IDbTransaction BeginTransaction();
    }
}
