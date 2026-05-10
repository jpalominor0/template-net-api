
namespace FNT_Domain.ComprobantesApecAggregates.Interface
{
    public interface IComprobantesApecRepository : IRepository<ComprobanteResponse>
    {
        Task<string> GetComprobanteJsonAsync(string c_IDDependencia, int n_Tipo, int n_IDSerie, int n_IDDocuVenta);
    }
}
