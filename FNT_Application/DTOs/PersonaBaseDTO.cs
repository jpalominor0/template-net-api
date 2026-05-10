
namespace FNT_Application.DTOs
{
    public class PersonaBaseDTO
    {
        public string Nombres { get; set; } = null!;
        public string ApellidoPaterno { get; set; } = null!;
        public string? ApellidoMaterno { get; set; }
        public string? Celular { get; set; }
        public string? Telefono { get; set; }
        public string CorreoElectronico { get; set; } = null!;
        public string TipoDocumento { get; set; } = null!;
        public string NumeroDocumento { get; set; } = null!;
        public string ValidadorDni { get; set; }
        public string? Genero { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public string Pais { get; set; } = null!;
        public string FechaNacimiento { get; set; } = null!;
        public string Ubigeo { get; set; } = null!;
        public string? IDLugarTrabajo { get; set; }
    }
}
