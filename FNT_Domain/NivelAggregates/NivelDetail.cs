namespace FNT_Domain.NivelAggregates
{
    public class NivelDetail
    {
        public string Codigo { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public string? Compania { get; set; }
        public string? AgrupacionPortal { get; set; }
        public DateTime FechaModificacion { get; set; }
        public string? UsuarioModificacion { get; set; }
    }
}
