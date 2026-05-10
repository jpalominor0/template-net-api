namespace FNT_Domain.PersonaAggregates
{
    public class Persona
    {
        public string Idpersona { get; set; } = null!;

        public string ApellidoPaterno { get; set; } = null!;

        public string ApellidoMaterno { get; set; } = null!;

        public string Nombres { get; set; } = null!;

        public string? FotoRuta { get; set; }

        public string? Sexo { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        public string? TipoDocumento { get; set; }

        public string? Dni { get; set; }

        public string? Direccion { get; set; }

        public string? Departamento { get; set; } = null!;

        public string? Provincia { get; set; } = null!;

        public string? Distrito { get; set; } = null!;

        public string? TelefonofCasa { get; set; }

        public string? Celular { get; set; }

        public string? Email1 { get; set; }

        public string? Email2 { get; set; }

        public string? Email3 { get; set; }

        public string? Email4 { get; set; }

        public string? EstadoCivil { get; set; }

        public decimal Idcolegio { get; set; }

        public int IdpersonaN { get; set; }

        public string? GuidContacto { get; set; }
    }
}
