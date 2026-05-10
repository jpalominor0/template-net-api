namespace FNT_Domain.SedeAggregates.Interface
{
    public class CampusDetalle
    {
        public string Codigo { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public string CodigoSede { get; set; } = null!;
        public string DescripcionSede { get; set; } = null!;
        public DateTime FechaModificacion { get; set; }
        public string UsuarioModificacion { get; set; }
    }
}
