using FNT_Domain.CuentaCorrienteAggregates;
using FNT_Domain.CuentaCorrienteAggregates.Interface;

namespace FNT_Persistence.Repository
{
    public class CuentaCorrienteBannerRepository : Repository<CuentaCorrienteNRC>, ICuentaCorrienteBannerRepository
    {
        public CuentaCorrienteBannerRepository(AcademicContext context) : base(context)
        {
        }

        public async Task<Response<long>> AddCtaCorrienteNRC(string periodo, string bloque, string bloqueorigen, string nrc, string nrcorigen, long pidm, int idctacte, string usuariocreacion, string motivo, int activo)
        {
            var result = new Response<long>();
            var sql = "BEGIN SSAppPerifericos.SZKFAPI.p_insert_szrcief (:p_periodo, :p_bloque, :p_bloque_origen, :p_nrc, :p_nrc_origen, :p_pidm, :p_id_ctacte, :p_usuario_creacion, :p_motivo, :p_activo, :p_szticief_idmatricula, :p_err_code, :p_err_msg); END;";

            var idMatricula = new OracleParameter("p_szticief_idmatricula", OracleDbType.Int32)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            var errorCodeParam = new OracleParameter("p_err_code", OracleDbType.Varchar2, 50)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            var errorMsgParam = new OracleParameter("p_err_msg", OracleDbType.Varchar2, 4000)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            await _context.Database.ExecuteSqlRawAsync(sql,
                new OracleParameter("p_periodo", periodo),
                new OracleParameter("p_bloque", bloque),
                new OracleParameter("p_bloque_origen", bloqueorigen),
                new OracleParameter("p_nrc", nrc),
                new OracleParameter("p_nrc_origen", nrcorigen),
                new OracleParameter("p_pidm", pidm),
                new OracleParameter("p_id_ctacte", idctacte),
                new OracleParameter("p_usuario_creacion", usuariocreacion),
                new OracleParameter("p_motivo", motivo),
                new OracleParameter("p_activo", activo),
                idMatricula,
                errorCodeParam,
                errorMsgParam);

            result.IsSuccess = errorCodeParam.Value?.ToString() == Constants.Ok ? true : false;
            result.Message = errorMsgParam.Value?.ToString();
            result.Data = Util.ObjectToLong(idMatricula.Value?.ToString());
            return result;
        }
        public async Task<Response<bool>> UpdateCtaCorrienteNRC(long idmatricula, string periodo, string bloque, string bloqueorigen, string nrc, string nrcorigen, long pidm, int idctacte, string usuariomodificacion, string motivo, int activo)
        {
            var result = new Response<bool>();
            var sql = "BEGIN SSAppPerifericos.SZKFAPI.p_update_szrcief (:p_szticief_idmatricula, :p_periodo, :p_bloque, :p_bloque_origen, :p_nrc, :p_nrc_origen, :p_pidm, :p_id_ctacte, :p_usuario_modifica, :p_motivo, :p_activo, :p_err_code, :p_err_msg); END;";

            var errorCodeParam = new OracleParameter("p_err_code", OracleDbType.Varchar2, 50)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            var errorMsgParam = new OracleParameter("p_err_msg", OracleDbType.Varchar2, 4000)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            await _context.Database.ExecuteSqlRawAsync(sql,
                new OracleParameter("p_szticief_idmatricula", idmatricula),
                new OracleParameter("p_periodo", periodo),
                new OracleParameter("p_bloque", bloque),
                new OracleParameter("p_bloque_origen", bloqueorigen),
                new OracleParameter("p_nrc", nrc),
                new OracleParameter("p_nrc_origen", nrcorigen),
                new OracleParameter("p_pidm", pidm),
                new OracleParameter("p_id_ctacte", idctacte),
                new OracleParameter("p_usuario_modifica", usuariomodificacion),
                new OracleParameter("p_motivo", motivo),
                new OracleParameter("p_activo", activo),
                errorCodeParam,
                errorMsgParam);

            result.IsSuccess = errorCodeParam.Value?.ToString() == Constants.Ok ? true : false;
            result.Message = errorMsgParam.Value?.ToString();
            
            return result;
        }

        public async Task<Response<IEnumerable<CuentaCorrienteNRC>>> ObtenerCuentaCorrienteNRCPorIDCtaCorriente(long idctacte)
        {
            var results = new Response<IEnumerable<CuentaCorrienteNRC>>();
            var id = new OracleParameter("p_id_ctacte", idctacte);
            var cursorParam = new OracleParameter
            {
                ParameterName = "p_result",
                OracleDbType = OracleDbType.RefCursor,
                Direction = ParameterDirection.Output
            };

            var errorCodeParam = new OracleParameter("p_err_code", OracleDbType.Varchar2, 50)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            var errorMsgParam = new OracleParameter("p_err_msg", OracleDbType.Varchar2, 4000)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            var data = await _context.CuentaCorrienteNRCs
                .FromSqlRaw("BEGIN SSAppPerifericos.SZKFAPI.p_get_szrcief({0}, {1}, {2}, {3}); END;", id, cursorParam, errorCodeParam, errorMsgParam)
                .ToListAsync();

            results.IsSuccess = errorCodeParam.Value?.ToString() == Constants.Ok ? true : false;
            results.Message = errorMsgParam.Value?.ToString();
            results.Data = data;
            return results;
        }

        
    }
}
