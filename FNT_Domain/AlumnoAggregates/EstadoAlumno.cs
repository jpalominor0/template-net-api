namespace FNT_Domain.AlumnoAggregates
{
    public class EstadoAlumno
    {
        public string Pidm { get; set; }
        public string CodigoNivel { get; set; }
        public string NombreNivel { get; set; }
        public string CodigoPrograma { get; set; }
        public string NombrePrograma { get; set; }
        public string? CodigoEstadoEstudiante { get; set; }
        public string? EstadoEstudiante { get; set; }
        public string? CodigoTipoAlumno { get; set; }
        public string? TipoAlumno { get; set; }
        public string? CodigoEstadoPorCarrera { get; set; }
        public string? EstadoPorCarrera { get; set; }
    }
}
