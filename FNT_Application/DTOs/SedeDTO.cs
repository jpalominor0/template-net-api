namespace FNT_Application.DTOs
{
    public class SedeDTO
    {
        public string Codigo { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public DateTime FechaModificacion { get; set; }
        public string UsuarioModificacion { get; set; }
    }
}
