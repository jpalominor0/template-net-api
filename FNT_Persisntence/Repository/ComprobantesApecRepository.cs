using FNT_Domain.ComprobantesApecAggregates;
using FNT_Domain.ComprobantesApecAggregates.Interface;
using Microsoft.Data.SqlClient;

namespace FNT_Persistence.Repository
{
    public class ComprobantesApecRepository : RepositoryUcci<ComprobanteResponse>, IComprobantesApecRepository
    {
        public ComprobantesApecRepository(UcciContext context) : base(context)
        {
        }

        public async Task<string> GetComprobanteJsonAsync(string c_IDDependencia, int n_Tipo, int n_IDSerie, int n_IDDocuVenta)
        {

            var parameters = new[]
        {
            new SqlParameter("@c_IDDependencia", c_IDDependencia ?? (object)DBNull.Value),
            new SqlParameter("@n_Tipo", n_Tipo),
            new SqlParameter("@n_IDSerie", n_IDSerie),
            new SqlParameter("@n_IDDocuVenta", n_IDDocuVenta)
        };

            // Direct scalar query
            var result = await _context.ComprobanteResults
            .FromSqlRaw("EXEC [CIEF].[sp_Comprobante_JSON] @c_IDDependencia, @n_Tipo, @n_IDSerie, @n_IDDocuVenta", parameters)
            .ToListAsync();

            return result.FirstOrDefault()?.JsonResult;
        }
    }
}
