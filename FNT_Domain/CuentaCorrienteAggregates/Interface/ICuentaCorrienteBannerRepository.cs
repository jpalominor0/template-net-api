using FNT_CrossCutting;

namespace FNT_Domain.CuentaCorrienteAggregates.Interface
{
    public interface ICuentaCorrienteBannerRepository : IRepository<CuentaCorrienteNRC>
    {
        Task<Response<long>> AddCtaCorrienteNRC(string periodo, string bloque, string bloqueorigen, string nrc, string nrcorigen, long pidm, int idctacte, string usuariocreacion, string motivo, int activo);
        Task<Response<bool>> UpdateCtaCorrienteNRC(long idmatricula, string periodo, string bloque, string bloqueorigen, string nrc, string nrcorigen, long pidm, int idctacte, string usuariomodificacion, string motivo, int activo);
        Task<Response<IEnumerable<CuentaCorrienteNRC>>> ObtenerCuentaCorrienteNRCPorIDCtaCorriente(long idctacte);
    }
}
