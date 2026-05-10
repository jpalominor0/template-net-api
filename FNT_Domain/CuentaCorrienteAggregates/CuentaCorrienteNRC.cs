namespace FNT_Domain.CuentaCorrienteAggregates
{
    public class CuentaCorrienteNRC
    {
        public long IDMATRICULA {  get; set; }
        public string PERIODO {  get; set; }
        public string? BLOQUE {  get; set; }
        public string? BLOQUE_ORIGEN {  get; set; }
        public string? NRC {  get; set; }
        public string? NRC_ORIGEN {  get; set; }
        public long PIDM {  get; set; }
        public int ID_CTACORRIENTE {  get; set; }
        public DateTime FECHA_CREACION {  get; set; }
        public string? USUARIO_CREACION {  get; set; }
        public string? MOTIVO {  get; set; }
        public int ACTIVO { get; set; }
    }
}
