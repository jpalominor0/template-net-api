
namespace FNT_Domain.PersonaAggregates
{
    public class PersonaBase
    {
        public string Nombres {  get; set; } = null!;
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
        public string Pais {  get; set; } = null!;
        public string FechaNacimiento { get; set; } = null!;
        public string Ubigeo {  get; set; } = null!;
        public string? IDLugarTrabajo {  get; set; }
    }

    public class PersonaBaseResult
    {
        public int Result { get; set; }
        public string? strResult { get; set; }
        public string? IDPersona { get; set; }
        public int? IDpersonaN { get; set; }
        public string? IDRegistroFormulario { get; set; }
        public string? ApMat { get; set; }
        public string? ApPat { get; set; }
        public string? celular { get; set; }
        public string?  correo { get; set; }
        public string? dniVal { get; set; }
        public string? fechaNac { get; set; }
        public string? genero { get; set; }
        public string? direccion { get; set; }
        public string? idLugarTrabajo { get; set; }
        public string? ubigeo { get; set; }
        public string? nombres { get; set; }
        public string? numDoc { get; set; }
        public string? telefono { get; set; }
        public string? pais { get; set; }
        public string? tipoDoc { get; set; }
        public string?  codecuf { get; set; }
    }
}
